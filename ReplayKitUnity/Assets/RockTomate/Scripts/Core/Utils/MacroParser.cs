using System.Collections.Generic;

namespace RockTomate.Scripts.Core.Utils
{
    /// <summary>
    /// Utility class used to parse macros.
    /// </summary>
    public static class MacroParser
    {
        /// <summary>
        /// Extracts macro parameters.
        /// </summary>
        /// <param name="parameterInput">Comma-separated macro parameters.</param>
        /// <returns>List of extracted parameters.</returns>
        public static IEnumerable<string> ExtractMacroParameters(string parameterInput)
        {
            var result = new List<string>();

            // quote state, it's $0 is not inside quotes
            // and " or ' is it's inside quotes
            char quoteChar = '\0';
            
            // level of Parentheses, it's increased by 1 on every (
            // and decreased by 1 on every ). We handle commas those
            // are on Parentheses level = 0 and QuoteChar = 0
            int parenthesesLevel = 0;
            
            // start of token to put inside result, it's start of string
            // or position just after comma
            var startPos = 0;

            // loop through all symbols
            int i = 0;
            
            while (i < parameterInput.Length - 1)
            {
                // check is current character is quote
                if (parameterInput[i] == '\'' | parameterInput[i] == '\"')
                {
                    // if it's not "quoted state"
                    if (quoteChar == '\0')
                        // turn on quoted state
                        quoteChar = parameterInput[i];
                    else if (quoteChar == parameterInput[i])
                        // turn on quote character
                        quoteChar = '\0';
                }

                // handle Parentheses and commas those are out of quotes only            
                // therefore check for quoted state, 
                if (quoteChar == '\0')
                {
                    // handle parentheses level
                    // increase level of every (
                    if (parameterInput[i] == '(')
                        parenthesesLevel = parenthesesLevel + 1;
                    else if (parameterInput[i] == ')')
                        // decrease level of every closing bracket
                        parenthesesLevel = parenthesesLevel - 1;
                    else if (parameterInput[i] == ',' & parenthesesLevel == 0)
                    {
                        // add substring between previous comma and current comma
                        result.Add(parameterInput.Substring(startPos, i - startPos)
                            .Replace("\\\"", "\"")
                            .Replace("\\\'", "\'")
                            .Replace("\\\\", "\\").
                            Trim()
                        );
                        
                        // store start pos as follow position after current comma
                        startPos = i + 1;
                    }
                }
                else if (parameterInput[i] == '\\')
                {
                    // skip escaped quotes and etc
                    i++;
                }

                i++;
            }

            // Add ending            
            result.Add(parameterInput.Substring(startPos, parameterInput.Length - startPos)
                .Replace("\\\"", "\"")
                .Replace("\\\'", "\'")
                .Replace("\\\\", "\\")
                .Trim()
            );

            return result;
        }
    }
}