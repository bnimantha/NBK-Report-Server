using System;
using System.Collections;
using System.Text;

namespace Com.Isi.Servers.ReportServer
{
    public class CategoryCollection
    {
        #region Private Fields

        private const string upperChar = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        private const string lowerChar = "abcdefghjkmnpqrstuvwxyz";
        private const string integerChar = "23456789";
        private const string specialChar = "@#^+=~*";
        private bool _includeUpperChar = false;
        private bool _includeLowerChar = false;
        private bool _includeInteger = false;
        private bool _includeSpecialChar = false;

        #endregion

        #region Constructors

        public CategoryCollection(bool includeUpperChar, bool includeLowerChar, bool includeInteger, bool includeSpecialChar)
        {
            m_allPasswordChars = string.Empty;
            m_mandatory = 0;

            if (includeUpperChar)
            {
                m_categories.Add(new Category(upperChar));
                m_allPasswordChars += upperChar;
                _includeUpperChar = true;
                m_mandatory++;
            }
            if (includeInteger)
            {
                m_categories.Add(new Category(integerChar));
                m_allPasswordChars += integerChar;
                _includeInteger = true;
                m_mandatory++;
            }
            if (includeSpecialChar)
            {
                m_categories.Add(new Category(specialChar));
                m_allPasswordChars += specialChar;
                _includeSpecialChar = true;
                m_mandatory++;
            }
            if (includeLowerChar || m_categories.Count == 0)
            {
                m_categories.Add(new Category(lowerChar));
                m_allPasswordChars += lowerChar;
                _includeLowerChar = true;
                m_mandatory++;
            }
        }

        #endregion

        #region Members

        private ArrayList m_categories = new ArrayList();
        private int m_mandatory;
        private string m_allPasswordChars;

        #endregion

        #region Private methods

        public int CategoryOccursCount()
        {
            int count = 0;
            foreach (Category cat in m_categories)
            {
                if (cat.Occurs)
                {
                    count++;
                }
            }
            return count;
        }

        private Category MissingCategory()
        {
            foreach (Category cat in m_categories)
            {
                if (!cat.Occurs)
                {
                    return cat;
                }
            }
            return null;
        }

        #endregion

        #region Public interface

        public char Projection(byte b)
        {
            double ratio = b * (m_allPasswordChars.Length - 1) / 256d;
            int index = (int)Math.Round(ratio);
            char c = m_allPasswordChars[index];
            return c;
        }

        public void Process(char c)
        {
            foreach (Category cat in m_categories)
            {
                if (cat.Process(c))
                {
                    break;
                }
            }
        }

        public void CheckComplexity(StringBuilder password)
        {
            if (password.Length < m_mandatory)
            {
                return;
            }

            int categoryOccurenceCount = CategoryOccursCount();
            if (categoryOccurenceCount >= m_mandatory)
            {
                return;
            }

            int demand = m_mandatory - categoryOccurenceCount;
            byte[] random = PasswordGenerator.GetRandomBytes(demand);

            int processed = 0;
            int loopCount = 0;
            while (processed < demand && loopCount < m_mandatory)
            {
                loopCount++;

                foreach (Category cat in m_categories)
                {
                    if (processed >= demand)
                    {
                        break;
                    }

                    if (cat.IsReplaceable)
                    {
                        Category missingCategory = MissingCategory();
                        char c = missingCategory.Projection(random[processed]);
                        cat.Replace(password, c);
                        missingCategory.Process(c);
                        processed++;
                    }
                }
            }
        }
        #endregion

        #region Method: IsValid

        public bool IsValid(string password, out string invalidMessage)
        {
            bool includeUpper = false;
            bool includeLower = false;
            bool includeInt = false;
            bool includeSpecial = false;
            invalidMessage = "";
            bool valid = true;

            for (int i = 0; i < password.Length; i++)
            {
                if (!includeUpper && upperChar.Contains(password.Substring(i, 1)))
                    includeUpper = true;
                if (!includeLower && lowerChar.Contains(password.Substring(i, 1)))
                    includeLower = true;
                if (!includeInt && integerChar.Contains(password.Substring(i, 1)))
                    includeInt = true;
                if (!includeSpecial && specialChar.Contains(password.Substring(i, 1)))
                    includeSpecial = true;
            }

            if (_includeLowerChar && !includeLower)
            {
                invalidMessage += ", must contain at least one lower case letter [a-z]";
                valid = false;
            }
            if (_includeUpperChar && !includeUpper)
            {
                invalidMessage += ", must contain at least one upper case letter [A-Z]";
                valid = false;
            }
            if (_includeInteger && !includeInt)
            {
                invalidMessage += ", must contain at least one digit [0-9]";
                valid = false;
            } if (_includeSpecialChar && !includeSpecial)
            {
                invalidMessage += string.Format(", must contain at least one special character Valid special characters are - {0}", specialChar);
                valid = false;
            }
            return valid;
        }

        #endregion
    }
}
