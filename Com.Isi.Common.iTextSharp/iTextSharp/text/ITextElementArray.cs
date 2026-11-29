using System;

namespace Com.Isi.Common.iTextSharp.text {
    /// <summary>
    /// Interface for a text element to which other objects can be added.
    /// </summary>
    /// <seealso cref="T:Com.Isi.Common.iTextSharp.text.Phrase"/>
    /// <seealso cref="T:Com.Isi.Common.iTextSharp.text.Paragraph"/>
    /// <seealso cref="T:Com.Isi.Common.iTextSharp.text.Section"/>
    /// <seealso cref="T:Com.Isi.Common.iTextSharp.text.ListItem"/>
    /// <seealso cref="T:Com.Isi.Common.iTextSharp.text.Chapter"/>
    /// <seealso cref="T:Com.Isi.Common.iTextSharp.text.Anchor"/>
    /// <seealso cref="T:Com.Isi.Common.iTextSharp.text.Cell"/>
    public interface ITextElementArray : IElement {
        /// <summary>
        /// Adds an object to the TextElementArray.
        /// </summary>
        /// <param name="o">an object that has to be added</param>
        /// <returns>true if the addition succeeded; false otherwise</returns>
        bool Add(Object o);
    }
}
