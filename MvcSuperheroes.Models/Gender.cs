
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;

namespace MvcSuperheroes.Models
{
    public partial class Gender : BaseObject
    {
        #region Properties
        private int _genderId;
        /// <summary>
        ///GenderId
        /// </summary>
        [ScaffoldColumn(false)]
        [DisplayName("Gender Id")]

        public int GenderId
        {
            get { return _genderId; }
            set { _genderId = value; }
        }

        private string _genderName;
        /// <summary>
        ///GenderName
        /// </summary>
        [Required(ErrorMessage = "This Gender Name is required.")]
        [DisplayName("Gender Name")]
        [DataType(DataType.Text)]
        [StringLength(20, MinimumLength = 1, ErrorMessage = "Gender Name cannot be null or empty or only have white space or 20 characters maximum.")]
        public string GenderName
        {
            get { return _genderName; }
            set { _genderName = value; }
        }

        private bool _genderActiveYesNo;
        /// <summary>
        ///GenderActiveYesNo
        /// </summary>
        [Required(ErrorMessage = "This Gender Active Yes No is required.")]
        [DisplayName("Gender Active Yes No")]

        public bool GenderActiveYesNo
        {
            get { return _genderActiveYesNo; }
            set { _genderActiveYesNo = value; }
        }


        #endregion

        #region Constants

        #endregion

        #region Instance Methods
        public Gender() : base()
        {
            _genderId = 0;
            _genderName = string.Empty;
            _genderActiveYesNo = false;

        }
        #endregion

    }
}
