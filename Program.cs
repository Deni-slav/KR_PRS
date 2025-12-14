using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;

namespace SchemasComparison
{
    /// <summary>
    /// Основна програма за сравнение на XML Schema (XSD) и JSON Schema
    /// Демонстрира валидация на продуктов каталог с двете технологии
    /// </summary>
    class Program
    {
        // Пътища до файловете
        private static readonly string SchemasDir = "Schemas";
        private static readonly string DataDir = "Data";
        
        private static readonly string XsdSchemaPath = Path.Combine(SchemasDir, "ProductCatalog.xsd");
        private static readonly string JsonSchemaPath = Path.Combine(SchemasDir, "ProductCatalog.schema.json");
        
        private static readonly string ValidXmlPath = Path.Combine(DataDir, "ValidCatalog.xml");
        private static readonly string InvalidXmlPath = Path.Combine(DataDir, "InvalidCatalog.xml");
        private static readonly string ValidJsonPath = Path.Combine(DataDir, "ValidCatalog.json");
        private static readonly string InvalidJsonPath = Path.Combine(DataDir, "InvalidCatalog.json");

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            
            PrintHeader("СРАВНЕНИЕ НА XML SCHEMA И JSON SCHEMA");
            PrintSubHeader("Курсова работа: Денислав Илиев, Фак№501222018");
            
            // Демонстрация 1: Валидация на коректни данни
            RunDemo1_ValidDataValidation();
            
            // Демонстрация 2: Валидация на некоректни данни и сравнение на грешките
            RunDemo2_InvalidDataValidation();
            
            // Демонстрация 3: Сравнение на производителността
            RunDemo3_PerformanceComparison();
            
            // Демонстрация 4: Сравнение на синтаксиса на схемите
            RunDemo4_SchemaSyntaxComparison();
            
            // Обобщение
            PrintSummary();
            
            Console.WriteLine("\n\nНатиснете произволен клавиш за изход...");
            Console.ReadKey();
        }

        #region Demo 1: Valid Data Validation
        
        /// <summary>
        /// Демонстрация 1: Валидация на коректни данни
        /// </summary>
        static void RunDemo1_ValidDataValidation()
        {
            PrintHeader("ДЕМОНСТРАЦИЯ 1: ВАЛИДАЦИЯ НА КОРЕКТНИ ДАННИ");
            
            // XML валидация
            PrintSubHeader("XML Schema (XSD) Валидация");
            var xmlResult = ValidateXml(ValidXmlPath, XsdSchemaPath);
            PrintValidationResult(xmlResult);
            
            Console.WriteLine();
            
            // JSON валидация
            PrintSubHeader("JSON Schema Валидация");
            var jsonResult = ValidateJson(ValidJsonPath, JsonSchemaPath);
            PrintValidationResult(jsonResult);
            
            // Сравнение
            PrintComparison("Валидни данни", 
                xmlResult.IsValid ? "Успешно" : "Неуспешно",
                jsonResult.IsValid ? "Успешно" : "Неуспешно");
        }
        
        #endregion

        #region Demo 2: Invalid Data Validation
        
        /// <summary>
        /// Демонстрация 2: Валидация на некоректни данни
        /// </summary>
        static void RunDemo2_InvalidDataValidation()
        {
            PrintHeader("ДЕМОНСТРАЦИЯ 2: ВАЛИДАЦИЯ НА НЕКОРЕКТНИ ДАННИ");
            
            // XML валидация
            PrintSubHeader("XML Schema (XSD) - Открити грешки");
            var xmlResult = ValidateXml(InvalidXmlPath, XsdSchemaPath);
            PrintValidationErrors(xmlResult, "XML");
            
            Console.WriteLine();
            
            // JSON валидация
            PrintSubHeader("JSON Schema - Открити грешки");
            var jsonResult = ValidateJson(InvalidJsonPath, JsonSchemaPath);
            PrintValidationErrors(jsonResult, "JSON");
            
            // Анализ на разликите
            PrintErrorAnalysis(xmlResult, jsonResult);
        }
        
        #endregion

        #region Demo 3: Performance Comparison
        
        /// <summary>
        /// Демонстрация 3: Сравнение на производителността
        /// </summary>
        static void RunDemo3_PerformanceComparison()
        {
            PrintHeader("ДЕМОНСТРАЦИЯ 3: СРАВНЕНИЕ НА ПРОИЗВОДИТЕЛНОСТТА");
            
            const int iterations = 100;
            
            // Зареждане на схемите предварително
            var xsdSchema = LoadXsdSchema(XsdSchemaPath);
            var jsonSchema = LoadJsonSchema(JsonSchemaPath);
            
            string xmlContent = File.ReadAllText(ValidXmlPath);
            string jsonContent = File.ReadAllText(ValidJsonPath);
            
            // XML Performance
            var xmlStopwatch = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                ValidateXmlContent(xmlContent, xsdSchema);
            }
            xmlStopwatch.Stop();
            
            // JSON Performance
            var jsonStopwatch = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                ValidateJsonContent(jsonContent, jsonSchema);
            }
            jsonStopwatch.Stop();
            
            // Резултати
            Console.WriteLine("┌─────────────────────────────────────────────────────────┐");
            Console.WriteLine("│             РЕЗУЛТАТИ ОТ ПРОИЗВОДИТЕЛНОСТ               │");
            Console.WriteLine("├─────────────────────────────────────────────────────────┤");
            Console.WriteLine($"│ XML Schema:  {xmlStopwatch.ElapsedMilliseconds,6} ms за {iterations} валидации          │");
            Console.WriteLine($"│              {xmlStopwatch.ElapsedMilliseconds / (double)iterations,6:F2} ms средно на валидация       │");
            Console.WriteLine("├─────────────────────────────────────────────────────────┤");
            Console.WriteLine($"│ JSON Schema: {jsonStopwatch.ElapsedMilliseconds,6} ms за {iterations} валидации          │");
            Console.WriteLine($"│              {jsonStopwatch.ElapsedMilliseconds / (double)iterations,6:F2} ms средно на валидация       │");
            Console.WriteLine("└─────────────────────────────────────────────────────────┘");
            
            var faster = xmlStopwatch.ElapsedMilliseconds < jsonStopwatch.ElapsedMilliseconds ? "XML" : "JSON";
            var ratio = Math.Max(xmlStopwatch.ElapsedMilliseconds, jsonStopwatch.ElapsedMilliseconds) / 
                       (double)Math.Max(1, Math.Min(xmlStopwatch.ElapsedMilliseconds, jsonStopwatch.ElapsedMilliseconds));
            
            Console.WriteLine($"\n{faster} Schema е по-бърз с коефициент {ratio:F2}x");
        }
        
        #endregion

        #region Demo 4: Schema Syntax Comparison
        
        /// <summary>
        /// Демонстрация 4: Сравнение на синтаксиса
        /// </summary>
        static void RunDemo4_SchemaSyntaxComparison()
        {
            PrintHeader("ДЕМОНСТРАЦИЯ 4: СРАВНЕНИЕ НА СИНТАКСИСА");
            
            // Пример 1: Pattern/Regex
            PrintSubHeader("1. Pattern (Regular Expression) ограничение за SKU");
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nXML Schema (XSD):");
            Console.ResetColor();
            Console.WriteLine(@"  <xs:simpleType name=""SKUType"">
    <xs:restriction base=""xs:string"">
      <xs:pattern value=""[A-Z]{2,3}-[0-9]{4,6}""/>
    </xs:restriction>
  </xs:simpleType>");
            
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nJSON Schema:");
            Console.ResetColor();
            Console.WriteLine(@"  ""sku"": {
    ""type"": ""string"",
    ""pattern"": ""^[A-Z]{2,3}-[0-9]{4,6}$""
  }");
            
            // Пример 2: Enumeration
            PrintSubHeader("2. Enumeration ограничение за категория");
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nXML Schema (XSD):");
            Console.ResetColor();
            Console.WriteLine(@"  <xs:simpleType name=""CategoryType"">
    <xs:restriction base=""xs:string"">
      <xs:enumeration value=""Electronics""/>
      <xs:enumeration value=""Clothing""/>
      <xs:enumeration value=""Books""/>
      ...
    </xs:restriction>
  </xs:simpleType>");
            
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nJSON Schema:");
            Console.ResetColor();
            Console.WriteLine(@"  ""category"": {
    ""type"": ""string"",
    ""enum"": [""Electronics"", ""Clothing"", ""Books"", ...]
  }");
            
            // Пример 3: Numeric constraints
            PrintSubHeader("3. Числови ограничения за цена");
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nXML Schema (XSD):");
            Console.ResetColor();
            Console.WriteLine(@"  <xs:simpleType name=""PositiveDecimalType"">
    <xs:restriction base=""xs:decimal"">
      <xs:minExclusive value=""0""/>
      <xs:maxInclusive value=""999999.99""/>
      <xs:fractionDigits value=""2""/>
    </xs:restriction>
  </xs:simpleType>");
            
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nJSON Schema:");
            Console.ResetColor();
            Console.WriteLine(@"  ""amount"": {
    ""type"": ""number"",
    ""exclusiveMinimum"": 0,
    ""maximum"": 999999.99,
    ""multipleOf"": 0.01
  }");
            
            // Пример 4: Complex types and nesting
            PrintSubHeader("4. Композитни типове и референции");
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nXML Schema (XSD) - използва complexType:");
            Console.ResetColor();
            Console.WriteLine(@"  <xs:complexType name=""PriceType"">
    <xs:simpleContent>
      <xs:extension base=""pc:PositiveDecimalType"">
        <xs:attribute name=""currency"" type=""pc:CurrencyType""/>
      </xs:extension>
    </xs:simpleContent>
  </xs:complexType>");
            
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nJSON Schema - използва $ref:");
            Console.ResetColor();
            Console.WriteLine(@"  ""price"": {
    ""$ref"": ""#/$defs/price""
  }
  // В $defs секцията:
  ""price"": {
    ""type"": ""object"",
    ""properties"": { ... }
  }");
            
            // Пример 5: Array constraints
            PrintSubHeader("5. Ограничения за масиви/списъци");
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nXML Schema (XSD):");
            Console.ResetColor();
            Console.WriteLine(@"  <xs:element name=""Tag"" type=""xs:string"" 
              minOccurs=""0"" maxOccurs=""10""/>");
            
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nJSON Schema:");
            Console.ResetColor();
            Console.WriteLine(@"  ""tags"": {
    ""type"": ""array"",
    ""items"": { ""type"": ""string"" },
    ""maxItems"": 10,
    ""uniqueItems"": true
  }");
        }
        
        #endregion

        #region XML Validation Methods
        
        static XmlSchemaSet LoadXsdSchema(string schemaPath)
        {
            var schemaSet = new XmlSchemaSet();
            schemaSet.Add("http://example.com/productcatalog", schemaPath);
            schemaSet.Compile();
            return schemaSet;
        }
        
        static ValidationResult ValidateXml(string xmlPath, string schemaPath)
        {
            var result = new ValidationResult();
            var errors = new List<string>();
            
            try
            {
                var settings = new XmlReaderSettings();
                settings.Schemas.Add("http://example.com/productcatalog", schemaPath);
                settings.ValidationType = ValidationType.Schema;
                settings.ValidationEventHandler += (sender, e) =>
                {
                    errors.Add($"[{e.Severity}] Ред {e.Exception?.LineNumber}: {e.Message}");
                    result.IsValid = false;
                };
                
                result.IsValid = true;
                
                using (var reader = XmlReader.Create(xmlPath, settings))
                {
                    while (reader.Read()) { }
                }
            }
            catch (Exception ex)
            {
                result.IsValid = false;
                errors.Add($"[Критична грешка] {ex.Message}");
            }
            
            result.Errors = errors;
            return result;
        }
        
        static bool ValidateXmlContent(string xmlContent, XmlSchemaSet schemaSet)
        {
            bool isValid = true;
            
            var settings = new XmlReaderSettings();
            settings.Schemas = schemaSet;
            settings.ValidationType = ValidationType.Schema;
            settings.ValidationEventHandler += (sender, e) => isValid = false;
            
            using (var stringReader = new StringReader(xmlContent))
            using (var reader = XmlReader.Create(stringReader, settings))
            {
                while (reader.Read()) { }
            }
            
            return isValid;
        }
        
        #endregion

        #region JSON Validation Methods
        
        static JSchema LoadJsonSchema(string schemaPath)
        {
            string schemaContent = File.ReadAllText(schemaPath);
            return JSchema.Parse(schemaContent);
        }
        
        static ValidationResult ValidateJson(string jsonPath, string schemaPath)
        {
            var result = new ValidationResult();
            var errors = new List<string>();
            
            try
            {
                string schemaContent = File.ReadAllText(schemaPath);
                string jsonContent = File.ReadAllText(jsonPath);
                
                JSchema schema = JSchema.Parse(schemaContent);
                JToken json = JToken.Parse(jsonContent);
                
                IList<ValidationError> validationErrors;
                result.IsValid = json.IsValid(schema, out validationErrors);
                
                foreach (var error in validationErrors)
                {
                    errors.Add(FormatJsonError(error));
                }
            }
            catch (Exception ex)
            {
                result.IsValid = false;
                errors.Add($"[Критична грешка] {ex.Message}");
            }
            
            result.Errors = errors;
            return result;
        }
        
        static bool ValidateJsonContent(string jsonContent, JSchema schema)
        {
            JToken json = JToken.Parse(jsonContent);
            return json.IsValid(schema);
        }
        
        static string FormatJsonError(ValidationError error, int depth = 0)
        {
            var sb = new StringBuilder();
            string indent = new string(' ', depth * 2);
            
            sb.AppendLine($"{indent}[{error.ErrorType}] Път: {error.Path}");
            sb.Append($"{indent}  {error.Message}");
            
            foreach (var childError in error.ChildErrors)
            {
                sb.AppendLine();
                sb.Append(FormatJsonError(childError, depth + 1));
            }
            
            return sb.ToString();
        }
        
        #endregion

        #region Helper Methods
        
        static void PrintHeader(string text)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(new string('═', 70));
            Console.WriteLine($"  {text}");
            Console.WriteLine(new string('═', 70));
            Console.ResetColor();
        }
        
        static void PrintSubHeader(string text)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n▶ {text}");
            Console.WriteLine(new string('─', 50));
            Console.ResetColor();
        }
        
        static void PrintValidationResult(ValidationResult result)
        {
            if (result.IsValid)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("  ✓ Валидацията премина успешно!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  ✗ Валидацията НЕ премина! Намерени {result.Errors.Count} грешки.");
            }
            Console.ResetColor();
        }
        
        static void PrintValidationErrors(ValidationResult result, string type)
        {
            if (result.IsValid)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("  Няма открити грешки.");
                Console.ResetColor();
                return;
            }
            
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  Открити {result.Errors.Count} грешки:\n");
            Console.ResetColor();
            
            int count = 0;
            foreach (var error in result.Errors)
            {
                count++;
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write($"  {count}. ");
                Console.ResetColor();
                Console.WriteLine(error);
                
                if (count >= 10)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine($"\n  ... и още {result.Errors.Count - 10} грешки");
                    Console.ResetColor();
                    break;
                }
            }
        }
        
        static void PrintComparison(string aspect, string xmlResult, string jsonResult)
        {
            Console.WriteLine("\n┌────────────────────────────────────────────────────────┐");
            Console.WriteLine($"│ Сравнение: {aspect,-43} │");
            Console.WriteLine("├────────────────────────────────────────────────────────┤");
            Console.WriteLine($"│ XML Schema:  {xmlResult,-41} │");
            Console.WriteLine($"│ JSON Schema: {jsonResult,-41} │");
            Console.WriteLine("└────────────────────────────────────────────────────────┘");
        }
        
        static void PrintErrorAnalysis(ValidationResult xmlResult, ValidationResult jsonResult)
        {
            Console.WriteLine($"\n  Общо грешки XML:  {xmlResult.Errors.Count}");
            Console.WriteLine($"  Общо грешки JSON: {jsonResult.Errors.Count}");
        }
        
        static void PrintSummary()
        {
            PrintHeader("ОБОБЩЕНИЕ");
            
            Console.WriteLine("\n  XML Schema: XML данни, SOAP, атрибути, строг ред");
            Console.WriteLine("  JSON Schema: REST APIs, компактен синтаксис, гъвкавост");
        }
        
        #endregion
    }

    /// <summary>
    /// Клас за съхранение на резултата от валидация
    /// </summary>
    class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
