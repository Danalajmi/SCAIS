using System;
using System.Data;
using System.Xml;

namespace SCAIS
{
    // Only the displayed fields are saved. Never deserialize arbitrary DataSet schemas.
    internal sealed class ReportSnapshot
    {
        private readonly XmlDocument xml = new XmlDocument { XmlResolver = null };
        public string Content { get { return xml.OuterXml; } }
        public string Kind { get { return Get("kind"); } }
        public int Student { get { return int.Parse(Get("student")); } }

        internal ReportSnapshot(int student, string kind)
        {
            xml.AppendChild(xml.CreateElement("report"));
            Set("version", "1");
            Set("student", student.ToString());
            Set("kind", kind);
        }

        internal ReportSnapshot(string content, int student, string kind)
        {
            using (var text = new System.IO.StringReader(content))
            using (var reader = XmlReader.Create(text, new XmlReaderSettings {
                DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
                xml.Load(reader);
            if (Get("version") != "1" || Student != student || Kind != kind ||
                (kind != "Advising" && kind != "Progress"))
                throw new InvalidOperationException("Invalid report.");
        }

        internal void Set(string key, string value)
        {
            var node = xml.CreateElement(key);
            node.InnerText = value;
            xml.DocumentElement.AppendChild(node);
        }

        internal string Get(string key)
        {
            var node = xml.DocumentElement[key];
            if (node == null) throw new InvalidOperationException("Missing report field.");
            return node.InnerText;
        }

        internal int? Adviser;
        internal string Notes;
        internal int? Percent;
        internal bool HasRows { get { return xml.DocumentElement["row"] != null; } }

        internal void Add(string id, string code, string title, string status, string term, string credits)
        {
            var row = xml.CreateElement("row");
            xml.DocumentElement.AppendChild(row);
            string[] values = { id, code, title, status, term, credits };
            for (int i=0; i<columns.Length; i++)
            {
                var field = xml.CreateElement(columns[i]);
                field.InnerText = values[i];
                row.AppendChild(field);
            }
        }

        private static readonly string[] columns = { "CourseID", "CourseCode", "Title", "Status", "Term", "Credits" };

        internal DataTable Courses()
        {
            var table = new DataTable();
            foreach (var name in columns) table.Columns.Add(name);
            foreach (XmlElement row in xml.DocumentElement.SelectNodes("row"))
            {
                var item = table.NewRow();
                foreach (var name in columns) item[name] = row[name].InnerText;
                table.Rows.Add(item);
            }
            return table;
        }
    }
}
