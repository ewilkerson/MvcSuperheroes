
    using System;
    using System.Collections.Generic;
    using System.Data;
    using Dapper;
    using System.IO;
    using System.Web;
    using System.Xml.Serialization;
    using System.Linq;
    using MvcSuperheroes.Models;
    using MvcSuperheroes.Models.Interface;

    namespace MvcSuperheroes.Repository
    {

    
    public partial class AdminGenderXmlRepository : SerializeDeserializeXmlRepository, IGenderRepository
    {

    #region AdminGenderXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlGender;

    public AdminGenderXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlGender = xmlFolder + "\\GenderXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlGender))
    {
    File.WriteAllText(xmlGender, "<?xml version=\"1.0\" encoding=\"utf-8\"?><GenderXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><GenderLists></GenderLists></GenderXml>");
    }


    }

    public IEnumerable<Gender> GetGenders()
    {
    List<Gender> genderLists = new List<Gender>();

    try
    {
    GenderXml genderXml = XmlDeserialize<GenderXml>(xmlGender);
    genderLists = genderXml.GenderLists;
    genderLists.Sort((u1, u2) => u1.GenderId.CompareTo(u2.GenderId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return genderLists;
    }

    public Gender GetGenderById(int genderId)
    {
    Gender gender = new Gender();

    try
    {

    if(genderId != 0)
    {

    List<Gender> genderLists = new List<Gender>();

    GenderXml genderXml = XmlDeserialize<GenderXml>(xmlGender);
    genderLists = genderXml.GenderLists.Where(a => a.GenderId == genderId).ToList();
    genderLists.Sort((u1, u2) => u1.GenderId.CompareTo(u2.GenderId));
    gender = genderLists.FirstOrDefault();

    }
    else
    {
    gender.ErrID = 1;
    gender.ErrText = "genderId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(gender);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gender;
    }

    public Gender InsertGender(Gender gender)
    {

    try
    {
    if(gender != null)
    {
    if(gender.GenderId != 0)
    {

    GenderXml genderXml = XmlDeserialize<GenderXml>(xmlGender);

    if (genderXml.GenderLists == null)
    {
    genderXml.GenderLists = new List<Gender>();
    }

    genderXml.GenderLists.Sort((u1, u2) => u1.GenderId.CompareTo(u2.GenderId));
    gender.GenderId = genderXml.GenderLists.Count == 0 ? 1 : genderXml.GenderLists.Max(x => x.GenderId) + 1;
    genderXml.GenderLists.Add(gender);
    XmlSerialize(genderXml, xmlGender);

    }
    else
    {
    gender.ErrID = 1;
    gender.ErrText = "GenderId cannot be zero.";
    }

    }
    else
    {
    gender = new Gender(){
    ErrID = 1,
    ErrText = "Gender cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(gender);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gender;
    }

    public Gender UpdateGender(Gender gender)
    {

    try
    {
    if(gender != null)
    {
    if(gender.GenderId != 0)
    {

    GenderXml genderXml = XmlDeserialize<GenderXml>(xmlGender);

    if (genderXml.GenderLists == null)
    {
    genderXml.GenderLists = new List<Gender>();
    }

    foreach (Gender _gender in genderXml.GenderLists)
    {
    if (_gender.GenderId == gender.GenderId)
    {
    _gender.GenderName = gender.GenderName;
_gender.GenderActiveYesNo = gender.GenderActiveYesNo;

    _gender.UpdateUserName = gender.UpdateUserName;
    _gender.UpdateFullName = gender.UpdateFullName;
    _gender.UpdateDate = gender.UpdateDate;
    XmlSerialize(genderXml, xmlGender);
    break;
    }
    }

    }
    else
    {
    gender.ErrID = 1;
    gender.ErrText = "GenderId cannot be zero.";
    }

    }
    else
    {
    gender = new Gender(){
    ErrID = 1,
    ErrText = "Gender cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(gender);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gender;
    }

    public Gender DeleteGender(int genderId, Gender gender)
    {

    try
    {

    if(gender != null)
    {
    if(genderId != 0)
    {

    GenderXml genderXml = XmlDeserialize<GenderXml>(xmlGender);

    if (genderXml.GenderLists == null)
    {
    genderXml.GenderLists = new List<Gender>();
    }

    genderXml.GenderLists.RemoveAll(x => x.GenderId == genderId);
    XmlSerialize(genderXml, xmlGender);

    gender.DeleteTrueFalse = true;

    }
    else
    {
    gender.ErrID = 1;
    gender.ErrText = "genderId cannot be zero.";
    }
    }
    else
    {
    gender = new Gender(){
    ErrID = 1,
    ErrText = "Gender cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(gender);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return gender;
    }

    private void XmlErrors(Gender gender)
    {
    gender.ErrID = 1;
    gender.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  