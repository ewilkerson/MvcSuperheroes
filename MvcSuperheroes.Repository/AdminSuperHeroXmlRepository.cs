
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

    
    public partial class AdminSuperHeroXmlRepository : SerializeDeserializeXmlRepository, ISuperHeroRepository
    {

    #region AdminSuperHeroXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlSuperHero;

    public AdminSuperHeroXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlSuperHero = xmlFolder + "\\SuperHeroXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlSuperHero))
    {
    File.WriteAllText(xmlSuperHero, "<?xml version=\"1.0\" encoding=\"utf-8\"?><SuperHeroXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><SuperHeroLists></SuperHeroLists></SuperHeroXml>");
    }


    }

    public IEnumerable<SuperHero> GetSuperHeros()
    {
    List<SuperHero> superHeroLists = new List<SuperHero>();

    try
    {
    SuperHeroXml superHeroXml = XmlDeserialize<SuperHeroXml>(xmlSuperHero);
    superHeroLists = superHeroXml.SuperHeroLists;
    superHeroLists.Sort((u1, u2) => u1.SuperHeroId.CompareTo(u2.SuperHeroId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superHeroLists;
    }

    public SuperHero GetSuperHeroById(int superHeroId)
    {
    SuperHero superHero = new SuperHero();

    try
    {

    if(superHeroId != 0)
    {

    List<SuperHero> superHeroLists = new List<SuperHero>();

    SuperHeroXml superHeroXml = XmlDeserialize<SuperHeroXml>(xmlSuperHero);
    superHeroLists = superHeroXml.SuperHeroLists.Where(a => a.SuperHeroId == superHeroId).ToList();
    superHeroLists.Sort((u1, u2) => u1.SuperHeroId.CompareTo(u2.SuperHeroId));
    superHero = superHeroLists.FirstOrDefault();

    }
    else
    {
    superHero.ErrID = 1;
    superHero.ErrText = "superHeroId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(superHero);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superHero;
    }

    public SuperHero InsertSuperHero(SuperHero superHero)
    {

    try
    {
    if(superHero != null)
    {
    if(superHero.SuperHeroId != 0)
    {

    SuperHeroXml superHeroXml = XmlDeserialize<SuperHeroXml>(xmlSuperHero);

    if (superHeroXml.SuperHeroLists == null)
    {
    superHeroXml.SuperHeroLists = new List<SuperHero>();
    }

    superHeroXml.SuperHeroLists.Sort((u1, u2) => u1.SuperHeroId.CompareTo(u2.SuperHeroId));
    superHero.SuperHeroId = superHeroXml.SuperHeroLists.Count == 0 ? 1 : superHeroXml.SuperHeroLists.Max(x => x.SuperHeroId) + 1;
    superHeroXml.SuperHeroLists.Add(superHero);
    XmlSerialize(superHeroXml, xmlSuperHero);

    }
    else
    {
    superHero.ErrID = 1;
    superHero.ErrText = "SuperHeroId cannot be zero.";
    }

    }
    else
    {
    superHero = new SuperHero(){
    ErrID = 1,
    ErrText = "SuperHero cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(superHero);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superHero;
    }

    public SuperHero UpdateSuperHero(SuperHero superHero)
    {

    try
    {
    if(superHero != null)
    {
    if(superHero.SuperHeroId != 0)
    {

    SuperHeroXml superHeroXml = XmlDeserialize<SuperHeroXml>(xmlSuperHero);

    if (superHeroXml.SuperHeroLists == null)
    {
    superHeroXml.SuperHeroLists = new List<SuperHero>();
    }

    foreach (SuperHero _superHero in superHeroXml.SuperHeroLists)
    {
    if (_superHero.SuperHeroId == superHero.SuperHeroId)
    {
    _superHero.SuperHeroUserInfoStatusID = superHero.SuperHeroUserInfoStatusID;
_superHero.SuperHeroUserInfoCompanyID = superHero.SuperHeroUserInfoCompanyID;
_superHero.SuperHero_name = superHero.SuperHero_name;
_superHero.Full_name = superHero.Full_name;
_superHero.Gender_id = superHero.Gender_id;
_superHero.Eye_colour_id = superHero.Eye_colour_id;
_superHero.Hair_colour_id = superHero.Hair_colour_id;
_superHero.Skin_colour_id = superHero.Skin_colour_id;
_superHero.Race_id = superHero.Race_id;
_superHero.Publisher_id = superHero.Publisher_id;
_superHero.Alignment_id = superHero.Alignment_id;
_superHero.Height_cm = superHero.Height_cm;
_superHero.Weight_kg = superHero.Weight_kg;
_superHero.SuperHeroActiveYesNo = superHero.SuperHeroActiveYesNo;

    _superHero.UpdateUserName = superHero.UpdateUserName;
    _superHero.UpdateFullName = superHero.UpdateFullName;
    _superHero.UpdateDate = superHero.UpdateDate;
    XmlSerialize(superHeroXml, xmlSuperHero);
    break;
    }
    }

    }
    else
    {
    superHero.ErrID = 1;
    superHero.ErrText = "SuperHeroId cannot be zero.";
    }

    }
    else
    {
    superHero = new SuperHero(){
    ErrID = 1,
    ErrText = "SuperHero cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(superHero);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superHero;
    }

    public SuperHero DeleteSuperHero(int superHeroId, SuperHero superHero)
    {

    try
    {

    if(superHero != null)
    {
    if(superHeroId != 0)
    {

    SuperHeroXml superHeroXml = XmlDeserialize<SuperHeroXml>(xmlSuperHero);

    if (superHeroXml.SuperHeroLists == null)
    {
    superHeroXml.SuperHeroLists = new List<SuperHero>();
    }

    superHeroXml.SuperHeroLists.RemoveAll(x => x.SuperHeroId == superHeroId);
    XmlSerialize(superHeroXml, xmlSuperHero);

    superHero.DeleteTrueFalse = true;

    }
    else
    {
    superHero.ErrID = 1;
    superHero.ErrText = "superHeroId cannot be zero.";
    }
    }
    else
    {
    superHero = new SuperHero(){
    ErrID = 1,
    ErrText = "SuperHero cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(superHero);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superHero;
    }

    private void XmlErrors(SuperHero superHero)
    {
    superHero.ErrID = 1;
    superHero.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  