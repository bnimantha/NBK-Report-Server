using System;
using System.Text;

namespace Com.Isi.Servers.ReportServer
{
    public class Category
    {
        public Category(string charSet)
        {
            m_charSet = charSet;
        }

        private string m_charSet;
        private int m_occurence = 0;

        public bool Occurs
        {
            get
            {
                return m_occurence > 0;
            }
        }

        public bool IsReplaceable
        {
            get
            {
                return m_occurence > 1;
            }
        }

        public bool Process(char c)
        {
            if (m_charSet.IndexOf(c) >= 0)
            {
                m_occurence++;
                return true;
            }
            return false;
        }

        public void Replace(StringBuilder password, char c)
        {
            for (int i = 0; i < password.Length; i++)
            {
                if (m_charSet.IndexOf(password[i]) >= 0)
                {
                    password[i] = c;
                    m_occurence--;
                    return;
                }
            }
        }

        public char Projection(byte b)
        {
            double ratio = b * (m_charSet.Length - 1) / 256d;
            int index = (int)Math.Round(ratio);
            char c = m_charSet[index];
            return c;
        }
    }
}
