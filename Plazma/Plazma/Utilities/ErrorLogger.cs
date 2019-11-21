using System;
using System.IO;
using System.Text;

namespace Plazma
{
    public static class ErrorLogger
    {
        public const string Filename = "error_log.txt";
        public const string Marker = "==========================================";

        public static void Write(Exception e)
        {
            Write(e.ToString());
        }

        public static void Write(string str)
        {
            if (Base.Instance.CurrentPlatform == Base.Platforms.Android)
                return;

            StringBuilder s = new StringBuilder();

            //Get the previous contents
            string content = "";
            if (File.Exists(Filename))
            {
                TextReader tr = new StreamReader(Filename);
                content = tr.ReadToEnd();
                tr.Close();

                if (!content.Contains(Marker))
                    content = "";
            }

            //Header
            if (Base.Instance != null)
                s.Append(Base.Instance.WindowTitle);
            else
                s.Append("Plazma Engine");
            s.AppendLine(" Error Log ");
            s.AppendLine(Marker);
            s.AppendLine();

            //Version Number
            if (Base.Instance.Version != null)
            {
                s.Append("v");
                s.AppendLine(Base.Instance.Version.ToString());
            }

            //Datetime
            s.AppendLine(DateTime.Now.ToString());

            //String
            s.AppendLine(str);

            //If the file wasn't empty, preserve the old errors
            if (content != "")
            {
                int at = content.IndexOf(Marker) + Marker.Length;
                string after = content.Substring(at);
                s.AppendLine(after);
            }

            TextWriter tw = new StreamWriter(Filename, false);
            tw.Write(s.ToString());
            tw.Close();
        }

        public static void Open()
        {
            if (File.Exists(Filename))
                System.Diagnostics.Process.Start(Filename);
        }

        public static void WriteAndOpen(string str)
        {
            if (Base.Instance.CurrentPlatform == Base.Platforms.Android)
                return;

            Write(str);
            Open();
        }

        public static void WriteAndOpen(Exception ex)
        {
            Write("An error occured: "+ex.Message);
            if (ex.InnerException != null)
                Write("\nAdditional details: " + ex.InnerException.Message);
            Write("\nCall stack:\n");
            Write(ex.StackTrace);
            Write("\n\n");
            Open();
        }

    }
}
