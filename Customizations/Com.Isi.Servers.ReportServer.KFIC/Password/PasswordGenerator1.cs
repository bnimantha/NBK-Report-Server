using System;
using System.Text;
using System.Reflection;
using System.Security.Cryptography;
using Com.Isi.Common.Shared;
using System.Data;
using Com.Isi.Client.ClientUtils;

namespace Com.Isi.Client.OMSClient
{
	/// <summary>
	/// Generate the Cryptographically Random and Strong Password.
	/// </summary>
	/// <remarks>
	/// The implementation idea in brief:                                  &lt;br/&gt;&lt;ol&gt;&lt;li&gt;
	/// Generate random bytes by RNGCryptoServiceProvider.                 &lt;/li&gt;&lt;li&gt;
	/// Project these random bytes to the character sets.                  &lt;/li&gt;&lt;li&gt;
	/// Check whether the number of the mandatory categories is satisfied. &lt;/li&gt;&lt;li&gt;
	/// If the count of the categories contained in the password
	/// is less then the mandatory are required                            &lt;/li&gt;&lt;li&gt;
	/// then generate next necessary random chars                          &lt;/li&gt;&lt;li&gt;
	/// and replace any char of the enough numerous categories in the password
	/// to achieve the requested number of the mandatory categories.       &lt;/li&gt;&lt;/ol&gt;
	/// </remarks>
	public static class PasswordGenerator
	{
        public const int maxPasswordLengthForEmployee = 99;
        public const int maxPasswordLengthForCustomer = 8;

		#region Members

		private static readonly RNGCryptoServiceProvider RNG = new RNGCryptoServiceProvider();
        private static CategoryCollection m_categories;

		#endregion

        #region Method: RandomLength

        private static int RandomLength(int minLength, int maxLength)
        {
            int scope = Math.Abs(maxLength - minLength);

            if (scope == 0)
            {
                return minLength;
            }

            byte[] randomBytes = GetRandomBytes(4);
            int random = BitConverter.ToInt32(randomBytes, 0);
            int projection = Projection(random, scope);

            return minLength + projection;
        } 

        #endregion

        #region Method: Projection

        private static int Projection(int random, int scope)
        {
            double rand = random;
            if (rand > 0)
            {
                rand += 1d;
            }
            double ratio = (rand + int.MaxValue + 1d) * scope / (2d * int.MaxValue + 2d);
            return (int)Math.Round(ratio);
        } 

        #endregion

        #region Method: GetRandomBytes

        public static byte[] GetRandomBytes(int length)
        {
            byte[] b = new byte[length];
            RNG.GetBytes(b);
            return b;
        } 

        #endregion

        #region Method: Generate
        /// <summary>
        /// Generate the random strong password.
        /// </summary>
        /// <param name="minPasswordLength">The minimal requested length of password.</param>
        /// <param name="maxPasswordLength">The maximal requested length of password.</param>
        /// <returns>Strong random password.</returns>
        public static string Generate(int institutionId, bool useInstitutionPWGenerationCriteria,bool employee)
        {
            string password = string.Empty;

            if (useInstitutionPWGenerationCriteria)
            {
                DataTable dtInstitute = Tables.zM05_BRANCHES_ALL.GetTable(false, "M05_BRANCH_CODE", "M05_BRANCH_ID = " + institutionId.ToString());
                if (dtInstitute != null)
                {
                    if (employee)
                    {
                        password = Generate(int.Parse(dtInstitute.Rows[0]["M05_MINIMUM_PASSWORD_LENGTH"].ToString()),
                            maxPasswordLengthForEmployee,
                            Utility.Get_Bool(dtInstitute.Rows[0]["M05_PWD_UPPERCASE_REQUIRED"]),
                            Utility.Get_Bool(dtInstitute.Rows[0]["M05_PWD_LOWERCASE_REQUIRED"]),
                            Utility.Get_Bool(dtInstitute.Rows[0]["M05_PWD_NUMBERS_REQUIRED"]),
                            Utility.Get_Bool(dtInstitute.Rows[0]["M05_PWD_SPECIALCHARS_REQUIRED"]));
                    }
                    else
                    {
                        password = Generate(int.Parse(dtInstitute.Rows[0]["M05_CUS_MINIMUM_PWD_LENGTH"].ToString()),
                            maxPasswordLengthForCustomer,
                            Utility.Get_Bool(dtInstitute.Rows[0]["M05_CUS_PWD_UPPERCASE_REQUIRED"]),
                            Utility.Get_Bool(dtInstitute.Rows[0]["M05_CUS_PWD_LOWERCASE_REQUIRED"]),
                            Utility.Get_Bool(dtInstitute.Rows[0]["M05_CUS_PWD_NUMBERS_REQUIRED"]),
                            Utility.Get_Bool(dtInstitute.Rows[0]["M05_CUS_PWD_SPECIALS_REQUIRED"]));

                    }
                }
            }
            else
                password = GetAutoLoginPwd();

            return password;
        }
        /// <summary>
        /// Generate the random strong password.
        /// </summary>
        /// <param name="minPasswordLength">The minimal requested length of password.</param>
        /// <param name="maxPasswordLength">The maximal requested length of password.</param>
        /// <returns>Strong random password.</returns>
        public static string Generate(int minPasswordLength, int maxPasswordLength)
        {
            return Generate(minPasswordLength, maxPasswordLength, true, true, true, true);
        }
        /// <summary>
        /// Generate the random strong password.
        /// </summary>
        /// <param name="minPasswordLength">The minimal requested length of password.</param>
        /// <param name="maxPasswordLength">The maximal requested length of password.</param>
        /// <returns>Strong random password.</returns>
        public static string Generate(int minPasswordLength, int maxPasswordLength, bool includeUpperChar, bool includeLowerChar, bool includeInteger, bool includeSpecialChar)
        {
            if (minPasswordLength < 0)
            {
                throw new ArgumentOutOfRangeException("The length of the password cannot be less than 0.", "minPasswordLength");
            }
            if (maxPasswordLength < 0)
            {
                throw new ArgumentOutOfRangeException("The length of the password cannot be less than 0.", "maxPasswordLength");
            }

            int passwordLength = RandomLength(minPasswordLength, maxPasswordLength);
            return Generate(passwordLength, includeUpperChar, includeLowerChar, includeInteger, includeSpecialChar);
        }

        /// <summary>
        /// Generate the random strong password.
        /// </summary>
        /// <param name="passwordLength">The requested length of password.</param>
        /// <returns>Strong random password.</returns>
        public static string Generate(int passwordLength, bool includeUpperChar, bool includeLowerChar, bool includeInteger, bool includeSpecialChar)
        {
            string invalidMessage = string.Empty;
            m_categories = new CategoryCollection(includeUpperChar, includeLowerChar, includeInteger, includeSpecialChar);

            if (passwordLength < 0)
            {
                throw new ArgumentOutOfRangeException("The length of the password cannot be less than 0.", "passwordLength");
            }

            StringBuilder password;
            byte[] radomBytes;

            do
	        {
                password = new StringBuilder(passwordLength);
                radomBytes = GetRandomBytes(passwordLength);

                foreach (byte rand in radomBytes)
                {
                    char c = m_categories.Projection(rand);
                    m_categories.Process(c);
                    password.Append(c);
                }
            } while (!m_categories.IsValid(password.ToString(), out invalidMessage));

            return password.ToString();
        }

        private static string GetAutoLoginPwd()
		{
			string sPwd="";

			int iZero= 0,iNine=0,iA=0,iZ=0,iRandNum=0,iCount=0,iLength=6;
			byte[] b = System.Text.Encoding.ASCII.GetBytes("2");

			iZero = Convert.ToInt16(b[0]);
			b = System.Text.Encoding.ASCII.GetBytes("9");
			iNine = Convert.ToInt16(b[0]);
			b = System.Text.Encoding.ASCII.GetBytes("A");
			iA = Convert.ToInt16(b[0]);
			b = System.Text.Encoding.ASCII.GetBytes("Z");
			iZ = Convert.ToInt16(b[0]);

			Random RandomClass = new Random();

			iCount=0;
			while (iCount < iLength)
			{
				iRandNum = RandomClass.Next(iZero, iZ);
				if (((iRandNum >= iZero) && (iRandNum <= iNine)) || ((iRandNum >= iA) && (iRandNum <= iZ)))
				{
                    char nextChar = Convert.ToChar(iRandNum);
                    if ((nextChar != 'i') && (nextChar != 'I') && (nextChar != 'o')
                        && (nextChar != 'O') && (nextChar != '1') && (nextChar != '0'))
                    {
                        sPwd = sPwd + Convert.ToChar(iRandNum);
                        iCount = iCount + 1;
                    }
				}
			}
			return sPwd;
		}

        #endregion

        #region Method: IsValid

        public static bool IsValid(string password, int minPasswordLength, int maxPasswordLength, bool includeUpperChar, bool includeLowerChar, bool includeInteger, bool includeSpecialChar)
        {
            invalidMessage = string.Empty;
            if (string.IsNullOrEmpty(password))
            {
                invalidMessage = string.Format("Password must be at least {0} charactors", minPasswordLength);
                return false;
            }
            if (minPasswordLength > password.Length || password.Length > maxPasswordLength)
            {
                invalidMessage = string.Format("Password must be within {0} to {1} length", minPasswordLength, maxPasswordLength);
                return false;
            }
            m_categories = new CategoryCollection(includeUpperChar, includeLowerChar, includeInteger, includeSpecialChar);
            return m_categories.IsValid(password, out invalidMessage);
        }
        #endregion

        #region Property: InvalidMessage

        private static string invalidMessage = string.Empty;

        public static string InvalidMessage
        {
            get { return invalidMessage; }
        }
        
        #endregion
	}
}
