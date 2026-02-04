using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace CSharpAssignment
{
    class Program
    {
        // Class-level field for scope demonstrations
        static int classField = 100;

        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           C# FUNDAMENTALS - ASSIGNMENT WITH ANSWERS                ║");
            Console.WriteLine("║                      20 Questions                                  ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════╝\n");



            #region Question 1: Regions
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 2: REGIONS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the purpose of #region and #endregion directives in C#? 
            //    How do they help in code organization?
            //
            // 
            // A: They are used to organize code by allowing sections to be collapsed
            //    or expanded in the editor, improving readability and navigation.
            Console.WriteLine("Q1: #region helps organize and collapse code blocks in the editor.");

            // ══════════════════════════════════════════════════════════════════════

            //Nested Region Example

            Console.WriteLine("\n" + new string('-', 70) + "\n");
            #endregion

            #region Question 2: Variable Declaration - Explicit vs Implicit
            // Explicit declaration: type is clearly specified
            int Number1 = 10;

            // Implicit declaration: compiler infers the type using 'var'
            var Number2 = 20;
            Console.WriteLine($"Q2: Explicit = {Number1}, Implicit = {Number2}");

            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 3: VARIABLE DECLARATION - EXPLICIT VS IMPLICIT
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the difference between explicit and implicit variable 
            //    declaration in C#? Provide examples of both.
            //
            // ══════════════════════════════════════════════════════════════════════



            // EXPLICIT DECLARATION
            // In explicit declaration, the data type is clearly specified when declaring the variable.
            // The compiler knows the variable’s type directly from the code.
            int number = 10;
            string name = "Haitham";
            double price = 100;


            // IMPLICIT DECLARATION 
            // In implicit declaration, the compiler automatically determines the data type
            // based on the assigned value using the var keyword.
            var num = 10;      // int
            var nam = "HAITHAM";  // string
            var pri = 150;   // double

            #endregion

            #region Question 3: Constants
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 4: CONSTANTS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Write the syntax for declaring a constant in C#. Why would you use 
            //    a constant instead of a regular variable?
            //
            // ══════════════════════════════════════════════════════════════════════

            // Constants are declared using the 'const' keyword.
            // They cannot be changed after compilation.

            // Constant examples
            const double PI = 3.14159;
            const int MaxUsers = 100;

            //  MaxUsers = 200;  this is false

            Console.WriteLine($"Q3: Constants -> PI = {PI}, MaxUsers = {MaxUsers}");


            #endregion

            #region Question 4: Class-level vs Method-level Scope
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 4: CLASS-LEVEL VS METHOD-LEVEL SCOPE
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Explain the difference between class-level scope and method-level 
            //    scope with examples.
            //
            // ══════════════════════════════════════════════════════════════════════

            // Class-level variables are accessible throughout the class.
            // Method-level variables exist only inside the method.
            int methodVariable = 50;
            Console.WriteLine($"Q4: Class field = {classField}, Method variable = {methodVariable}");
            #endregion

            #region Question 5: Block-level Scope
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 5: BLOCK-LEVEL SCOPE
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is block-level scope? Give an example showing a variable that 
            //    is only accessible within a specific block.
            //
            // ══════════════════════════════════════════════════════════════════════
            if (true)
            {
                int blockVariable = 30;
                Console.WriteLine($"Q5: Block variable inside block = {blockVariable}");
            }

            // blockVariable is NOT accessible here
            #endregion

            #region Question 6: Variable Lifetime - Local vs Static
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 6: VARIABLE LIFETIME - LOCAL VS STATIC
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is variable lifetime? Explain the lifetime of local variables 
            //    vs static variables.
            //
            // ══════════════════════════════════════════════════════════════════════
            // Local variables live until the method ends.
            // Static variables live for the entire lifetime of the application.
            Console.WriteLine("Q6: Local variables die after method execution; static live throughout app.");

            #endregion

            #region Question 7: Garbage Collector
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 7: GARBAGE COLLECTOR
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the Garbage Collector in C#? How does it affect the 
            //    lifetime of objects?
            //
            // ══════════════════════════════════════════════════════════════════════
            // The Garbage Collector automatically frees heap memory
            // for objects that are no longer referenced.
            Console.WriteLine("Q7: Garbage Collector manages memory and removes unused objects.");


            #endregion

            #region Question 8: Variable Shadowing
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 8: VARIABLE SHADOWING
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is variable shadowing in C#? Does C# allow shadowing in 
            //    nested blocks within the same method?
            //
            // ══════════════════════════════════════════════════════════════════════
            int value = 10;
            {
                // This shadows the outer variable
                int valueShadowed = 20;
                Console.WriteLine($"Q8: Inner value = {valueShadowed}");
            }
            Console.WriteLine("Q8: C# does NOT allow shadowing of variables in the same scope.");

            #endregion

            #region Question 9: C# Naming Rules
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 9: C# NAMING RULES
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: List five rules that must be followed when naming variables in C#.
            //
            // ══════════════════════════════════════════════════════════════════════

            // 1. Must start with a letter or underscore
            // 2. Cannot start with a number
            // 3. Cannot use reserved keywords
            // 4. Case-sensitive
            // 5. No special characters except underscore
            #endregion

            #region Question 10: Naming Conventions
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 10: NAMING CONVENTIONS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What naming conventions are recommended for: (a) local variables, 
            //    (b) class names, (c) constants?
            //
            // ══════════════════════════════════════════════════════════════════════

            // a) Local variables: camelCase
            // b) Class names: PascalCase
            // c) Constants: PascalCase
            #endregion

        }


    }
}