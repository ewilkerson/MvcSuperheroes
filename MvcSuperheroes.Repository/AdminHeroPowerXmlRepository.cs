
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

    
    public partial class AdminHeroPowerXmlRepository : SerializeDeserializeXmlRepository, IHeroPowerRepository
    {

    #region AdminHeroPowerXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlHeroPower;

    public AdminHeroPowerXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlHeroPower = xmlFolder + "\\HeroPowerXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlHeroPower))
    {
    File.WriteAllText(xmlHeroPower, "<?xml version=\"1.0\" encoding=\"utf-8\"?><HeroPowerXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><HeroPowerLists></HeroPowerLists></HeroPowerXml>");
    }


    }

    public IEnumerable<HeroPower> GetHeroPowers()
    {
    List<HeroPower> heroPowerLists = new List<HeroPower>();

    try
    {
    HeroPowerXml heroPowerXml = XmlDeserialize<HeroPowerXml>(xmlHeroPower);
    heroPowerLists = heroPowerXml.HeroPowerLists;
    heroPowerLists.Sort((u1, u2) => u1.HeroPowerId.CompareTo(u2.HeroPowerId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return heroPowerLists;
    }

    public HeroPower GetHeroPowerById(int heroPowerId)
    {
    HeroPower heroPower = new HeroPower();

    try
    {

    if(heroPowerId != 0)
    {

    List<HeroPower> heroPowerLists = new List<HeroPower>();

    HeroPowerXml heroPowerXml = XmlDeserialize<HeroPowerXml>(xmlHeroPower);
    heroPowerLists = heroPowerXml.HeroPowerLists.Where(a => a.HeroPowerId == heroPowerId).ToList();
    heroPowerLists.Sort((u1, u2) => u1.HeroPowerId.CompareTo(u2.HeroPowerId));
    heroPower = heroPowerLists.FirstOrDefault();

    }
    else
    {
    heroPower.ErrID = 1;
    heroPower.ErrText = "heroPowerId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(heroPower);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return heroPower;
    }

    public HeroPower InsertHeroPower(HeroPower heroPower)
    {

    try
    {
    if(heroPower != null)
    {
    if(heroPower.HeroPowerId != 0)
    {

    HeroPowerXml heroPowerXml = XmlDeserialize<HeroPowerXml>(xmlHeroPower);

    if (heroPowerXml.HeroPowerLists == null)
    {
    heroPowerXml.HeroPowerLists = new List<HeroPower>();
    }

    heroPowerXml.HeroPowerLists.Sort((u1, u2) => u1.HeroPowerId.CompareTo(u2.HeroPowerId));
    heroPower.HeroPowerId = heroPowerXml.HeroPowerLists.Count == 0 ? 1 : heroPowerXml.HeroPowerLists.Max(x => x.HeroPowerId) + 1;
    heroPowerXml.HeroPowerLists.Add(heroPower);
    XmlSerialize(heroPowerXml, xmlHeroPower);

    }
    else
    {
    heroPower.ErrID = 1;
    heroPower.ErrText = "HeroPowerId cannot be zero.";
    }

    }
    else
    {
    heroPower = new HeroPower(){
    ErrID = 1,
    ErrText = "HeroPower cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(heroPower);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return heroPower;
    }

    public HeroPower UpdateHeroPower(HeroPower heroPower)
    {

    try
    {
    if(heroPower != null)
    {
    if(heroPower.HeroPowerId != 0)
    {

    HeroPowerXml heroPowerXml = XmlDeserialize<HeroPowerXml>(xmlHeroPower);

    if (heroPowerXml.HeroPowerLists == null)
    {
    heroPowerXml.HeroPowerLists = new List<HeroPower>();
    }

    foreach (HeroPower _heroPower in heroPowerXml.HeroPowerLists)
    {
    if (_heroPower.HeroPowerId == heroPower.HeroPowerId)
    {
    _heroPower.Hero_id = heroPower.Hero_id;
_heroPower.Power_id = heroPower.Power_id;
_heroPower.HeroPowerActiveYesNo = heroPower.HeroPowerActiveYesNo;

    _heroPower.UpdateUserName = heroPower.UpdateUserName;
    _heroPower.UpdateFullName = heroPower.UpdateFullName;
    _heroPower.UpdateDate = heroPower.UpdateDate;
    XmlSerialize(heroPowerXml, xmlHeroPower);
    break;
    }
    }

    }
    else
    {
    heroPower.ErrID = 1;
    heroPower.ErrText = "HeroPowerId cannot be zero.";
    }

    }
    else
    {
    heroPower = new HeroPower(){
    ErrID = 1,
    ErrText = "HeroPower cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(heroPower);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return heroPower;
    }

    public HeroPower DeleteHeroPower(int heroPowerId, HeroPower heroPower)
    {

    try
    {

    if(heroPower != null)
    {
    if(heroPowerId != 0)
    {

    HeroPowerXml heroPowerXml = XmlDeserialize<HeroPowerXml>(xmlHeroPower);

    if (heroPowerXml.HeroPowerLists == null)
    {
    heroPowerXml.HeroPowerLists = new List<HeroPower>();
    }

    heroPowerXml.HeroPowerLists.RemoveAll(x => x.HeroPowerId == heroPowerId);
    XmlSerialize(heroPowerXml, xmlHeroPower);

    heroPower.DeleteTrueFalse = true;

    }
    else
    {
    heroPower.ErrID = 1;
    heroPower.ErrText = "heroPowerId cannot be zero.";
    }
    }
    else
    {
    heroPower = new HeroPower(){
    ErrID = 1,
    ErrText = "HeroPower cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(heroPower);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return heroPower;
    }

    private void XmlErrors(HeroPower heroPower)
    {
    heroPower.ErrID = 1;
    heroPower.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  