using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;

namespace CommonUtility
{
    public class Template
    {
        private Dictionary<string, string> dictReplace;

        public Template()
        {
            this.dictReplace = new Dictionary<string, string>();
        }

        /// <summary>
        /// takes in a template file and a dictionary object and doesa search and replace with it.
        /// </summary>
        /// <param name="filename">the template file in the emailtemplate directory</param>
        /// <param name="myDict">the dictionary object with the searchand replace pairings</param>
        /// <returns>on success, output contains the substituted template; on failure, contains the error string </returns>
        public bool getTemplateAndFill_FromFile(string filename, Dictionary<string, string> myDict, ref string output)
        {
            bool ret = false;

            StreamReader sr = null;

            try
            {
                // first we fetch our template
                // we expect a full filename
                if (File.Exists(filename))
                {
                    FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read);
                    sr = new StreamReader(fs);
                    string rawTemplate = sr.ReadToEnd();
                    string myoutput = output;

                    if (this.getTemplateAndFill_FromString(rawTemplate, myDict, ref myoutput) == false)
                    {
                        throw new Exception(myoutput);
                    }
                    else
                    {
                        ret = true;
                    }
                }
                else
                {
                    throw new Exception("File not found");
                }

            }
            catch (System.Exception ex)
            {
                output = ex.Message;
                ret = false;
            }
            finally
            {
                if (sr != null)
                {
                    sr.Close();
                }
            }

            return ret;
        }

        private string myReplace(Match m)
        {
            string mymatch = m.Value;
            mymatch = mymatch.Replace("[[", "").Replace("]]", "");

            return (this.dictReplace.ContainsKey(mymatch)) ? this.dictReplace[mymatch] : "";
        }

        /// <summary>
        /// takes in a string and a dictionary object and does a search andreplace with it.
        /// </summary>
        /// <param name="filename">the template file in the email templatedirectory</param>
        /// <param name="myDict">the dictionary object with the search andreplace pairings</param>
        /// <returns>on success, output contains the substituted template; on failure, contains the error string </returns>
        public bool getTemplateAndFill_FromString(string template, Dictionary<string, string> myDict, ref string output)
        {
            bool ret = false;
            
            // matches strings of the pattern [[firstname]], [[lastname]], etc...
            string strPattern = @"\[\[[A-Za-z0-9_]*\]\]";

            // setting the dictionary.
            this.dictReplace = myDict;

            try
            {
                // then we replace our template with fields from the dictionary.note the delegate
                MatchEvaluator myEval = new MatchEvaluator(this.myReplace);
                output = Regex.Replace(template, strPattern, myEval);
                ret = true;
            }
            catch (System.Exception ex)
            {
                output = ex.Message;
                ret = false;
            }

            return ret;
        }

        public static string getTemplateAndFill_FromString(string template, Dictionary<string, string> myDict)
        {            
            string output = null;

            // matches strings of the pattern [[firstname]], [[lastname]], etc...
            string strPattern = @"\[\[[A-Za-z0-9_]*\]\]";            

            try
            {
                // then we replace our template with fields from the dictionary.note the delegate
                MatchEvaluator myEval = new MatchEvaluator((m) =>
                {
                    string mymatch = m.Value;
                    mymatch = mymatch.Replace("[[", "").Replace("]]", "");

                    return (myDict.ContainsKey(mymatch)) ? myDict[mymatch] : "";
                });
                output = Regex.Replace(template, strPattern, myEval);
            }
            catch (System.Exception ex)
            {
                output = null;
            }

            return output;
        }

    }
}
