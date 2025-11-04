using API.Data;
using API.Models;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

namespace API.Services
{
    /// <summary>
    /// Provides the compiling and execution functionalities.
    /// </summary>
    public class DynamicCompiler
    {
        /// <summary>
        /// Dynamically compiles and executes C# code using Roslyn with a method call on a dynamic controller.
        /// </summary>
        /// <param name="code">The C# code to compile (e.g., class definition or helper methods).</param>
        /// <param name="methodName">The method to invoke on the controller.</param>
        /// <param name="db">The database context to pass to the global.</param>
        /// <param name="form">Optional form data passed to the method.</param>
        /// <returns>
        /// The result of the dynamically executed method.
        /// </returns>
        public async Task<object> ExecuteAsync(string code, string methodName, AppDbContext db, Dictionary<string, string> form = null)
        {
            // global data
            var global = new Global { Db = db, Form = form };

            // c sharp script options
            var scriptOptions = ScriptOptions.Default
                .WithReferences(AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location)))
                .WithImports(
                    "System", 
                    "System.Linq", 
                    "System.Collections.Generic",
                    "API.Data",
                    "API.Models"
                );

            // gets the correct method based on the http verbs
            string callCode = methodName == "Get"
                ? $"return new MyPageController().{methodName}(Db);"
                : $"return new MyPageController().{methodName}(Db, Form);";

            // full code to compile
            string fullCode = code + "\n" + callCode;

            // method being called accepts Db and Form as parameters
            return await CSharpScript.EvaluateAsync<object>(fullCode, scriptOptions, global, typeof(Global));
        }
    }
}
