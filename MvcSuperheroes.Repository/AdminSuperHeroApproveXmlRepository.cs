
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

    
    public partial class AdminSuperHeroApproveXmlRepository : SerializeDeserializeXmlRepository, ISuperHeroApproveRepository
    {

    #region AdminSuperHeroApproveXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlSuperHeroApprove;

    public AdminSuperHeroApproveXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlSuperHeroApprove = xmlFolder + "\\SuperHeroApproveXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlSuperHeroApprove))
    {
    File.WriteAllText(xmlSuperHeroApprove, "<?xml version=\"1.0\" encoding=\"utf-8\"?><SuperHeroApproveXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><SuperHeroApproveLists></SuperHeroApproveLists></SuperHeroApproveXml>");
    }


    }

    public IEnumerable<SuperHeroApprove> GetSuperHeroApproves()
    {
    List<SuperHeroApprove> superHeroApproveLists = new List<SuperHeroApprove>();

    try
    {
    SuperHeroApproveXml superHeroApproveXml = XmlDeserialize<SuperHeroApproveXml>(xmlSuperHeroApprove);
    superHeroApproveLists = superHeroApproveXml.SuperHeroApproveLists;
    superHeroApproveLists.Sort((u1, u2) => u1.SuperHeroApproveID.CompareTo(u2.SuperHeroApproveID));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superHeroApproveLists;
    }

    public SuperHeroApprove GetSuperHeroApproveById(int superHeroApproveID)
    {
    SuperHeroApprove superHeroApprove = new SuperHeroApprove();

    try
    {

    if(superHeroApproveID != 0)
    {

    List<SuperHeroApprove> superHeroApproveLists = new List<SuperHeroApprove>();

    SuperHeroApproveXml superHeroApproveXml = XmlDeserialize<SuperHeroApproveXml>(xmlSuperHeroApprove);
    superHeroApproveLists = superHeroApproveXml.SuperHeroApproveLists.Where(a => a.SuperHeroApproveID == superHeroApproveID).ToList();
    superHeroApproveLists.Sort((u1, u2) => u1.SuperHeroApproveID.CompareTo(u2.SuperHeroApproveID));
    superHeroApprove = superHeroApproveLists.FirstOrDefault();

    }
    else
    {
    superHeroApprove.ErrID = 1;
    superHeroApprove.ErrText = "superHeroApproveID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(superHeroApprove);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superHeroApprove;
    }

    public SuperHeroApprove InsertSuperHeroApprove(SuperHeroApprove superHeroApprove)
    {

    try
    {
    if(superHeroApprove != null)
    {
    if(superHeroApprove.SuperHeroApproveID != 0)
    {

    SuperHeroApproveXml superHeroApproveXml = XmlDeserialize<SuperHeroApproveXml>(xmlSuperHeroApprove);

    if (superHeroApproveXml.SuperHeroApproveLists == null)
    {
    superHeroApproveXml.SuperHeroApproveLists = new List<SuperHeroApprove>();
    }

    superHeroApproveXml.SuperHeroApproveLists.Sort((u1, u2) => u1.SuperHeroApproveID.CompareTo(u2.SuperHeroApproveID));
    superHeroApprove.SuperHeroApproveID = superHeroApproveXml.SuperHeroApproveLists.Count == 0 ? 1 : superHeroApproveXml.SuperHeroApproveLists.Max(x => x.SuperHeroApproveID) + 1;
    superHeroApproveXml.SuperHeroApproveLists.Add(superHeroApprove);
    XmlSerialize(superHeroApproveXml, xmlSuperHeroApprove);

    }
    else
    {
    superHeroApprove.ErrID = 1;
    superHeroApprove.ErrText = "SuperHeroApproveID cannot be zero.";
    }

    }
    else
    {
    superHeroApprove = new SuperHeroApprove(){
    ErrID = 1,
    ErrText = "SuperHeroApprove cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(superHeroApprove);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superHeroApprove;
    }

    public SuperHeroApprove UpdateSuperHeroApprove(SuperHeroApprove superHeroApprove)
    {

    try
    {
    if(superHeroApprove != null)
    {
    if(superHeroApprove.SuperHeroApproveID != 0)
    {

    SuperHeroApproveXml superHeroApproveXml = XmlDeserialize<SuperHeroApproveXml>(xmlSuperHeroApprove);

    if (superHeroApproveXml.SuperHeroApproveLists == null)
    {
    superHeroApproveXml.SuperHeroApproveLists = new List<SuperHeroApprove>();
    }

    foreach (SuperHeroApprove _superHeroApprove in superHeroApproveXml.SuperHeroApproveLists)
    {
    if (_superHeroApprove.SuperHeroApproveID == superHeroApprove.SuperHeroApproveID)
    {
    _superHeroApprove.SuperHeroId = superHeroApprove.SuperHeroId;
_superHeroApprove.UserInfoID = superHeroApprove.UserInfoID;
_superHeroApprove.UserInfoJobTitle = superHeroApprove.UserInfoJobTitle;

    _superHeroApprove.UpdateUserName = superHeroApprove.UpdateUserName;
    _superHeroApprove.UpdateFullName = superHeroApprove.UpdateFullName;
    _superHeroApprove.UpdateDate = superHeroApprove.UpdateDate;
    XmlSerialize(superHeroApproveXml, xmlSuperHeroApprove);
    break;
    }
    }

    }
    else
    {
    superHeroApprove.ErrID = 1;
    superHeroApprove.ErrText = "SuperHeroApproveID cannot be zero.";
    }

    }
    else
    {
    superHeroApprove = new SuperHeroApprove(){
    ErrID = 1,
    ErrText = "SuperHeroApprove cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(superHeroApprove);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superHeroApprove;
    }

    public SuperHeroApprove DeleteSuperHeroApprove(int superHeroApproveID, SuperHeroApprove superHeroApprove)
    {

    try
    {

    if(superHeroApprove != null)
    {
    if(superHeroApproveID != 0)
    {

    SuperHeroApproveXml superHeroApproveXml = XmlDeserialize<SuperHeroApproveXml>(xmlSuperHeroApprove);

    if (superHeroApproveXml.SuperHeroApproveLists == null)
    {
    superHeroApproveXml.SuperHeroApproveLists = new List<SuperHeroApprove>();
    }

    superHeroApproveXml.SuperHeroApproveLists.RemoveAll(x => x.SuperHeroApproveID == superHeroApproveID);
    XmlSerialize(superHeroApproveXml, xmlSuperHeroApprove);

    superHeroApprove.DeleteTrueFalse = true;

    }
    else
    {
    superHeroApprove.ErrID = 1;
    superHeroApprove.ErrText = "superHeroApproveID cannot be zero.";
    }
    }
    else
    {
    superHeroApprove = new SuperHeroApprove(){
    ErrID = 1,
    ErrText = "SuperHeroApprove cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(superHeroApprove);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superHeroApprove;
    }

    private void XmlErrors(SuperHeroApprove superHeroApprove)
    {
    superHeroApprove.ErrID = 1;
    superHeroApprove.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  