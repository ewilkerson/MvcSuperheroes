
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

    
    public partial class AdminSuperPowerXmlRepository : SerializeDeserializeXmlRepository, ISuperPowerRepository
    {

    #region AdminSuperPowerXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlSuperPower;

    public AdminSuperPowerXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlSuperPower = xmlFolder + "\\SuperPowerXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlSuperPower))
    {
    File.WriteAllText(xmlSuperPower, "<?xml version=\"1.0\" encoding=\"utf-8\"?><SuperPowerXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><SuperPowerLists></SuperPowerLists></SuperPowerXml>");
    }


    }

    public IEnumerable<SuperPower> GetSuperPowers()
    {
    List<SuperPower> superPowerLists = new List<SuperPower>();

    try
    {
    SuperPowerXml superPowerXml = XmlDeserialize<SuperPowerXml>(xmlSuperPower);
    superPowerLists = superPowerXml.SuperPowerLists;
    superPowerLists.Sort((u1, u2) => u1.SuperPowerId.CompareTo(u2.SuperPowerId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superPowerLists;
    }

    public SuperPower GetSuperPowerById(int superPowerId)
    {
    SuperPower superPower = new SuperPower();

    try
    {

    if(superPowerId != 0)
    {

    List<SuperPower> superPowerLists = new List<SuperPower>();

    SuperPowerXml superPowerXml = XmlDeserialize<SuperPowerXml>(xmlSuperPower);
    superPowerLists = superPowerXml.SuperPowerLists.Where(a => a.SuperPowerId == superPowerId).ToList();
    superPowerLists.Sort((u1, u2) => u1.SuperPowerId.CompareTo(u2.SuperPowerId));
    superPower = superPowerLists.FirstOrDefault();

    }
    else
    {
    superPower.ErrID = 1;
    superPower.ErrText = "superPowerId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(superPower);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superPower;
    }

    public SuperPower InsertSuperPower(SuperPower superPower)
    {

    try
    {
    if(superPower != null)
    {
    if(superPower.SuperPowerId != 0)
    {

    SuperPowerXml superPowerXml = XmlDeserialize<SuperPowerXml>(xmlSuperPower);

    if (superPowerXml.SuperPowerLists == null)
    {
    superPowerXml.SuperPowerLists = new List<SuperPower>();
    }

    superPowerXml.SuperPowerLists.Sort((u1, u2) => u1.SuperPowerId.CompareTo(u2.SuperPowerId));
    superPower.SuperPowerId = superPowerXml.SuperPowerLists.Count == 0 ? 1 : superPowerXml.SuperPowerLists.Max(x => x.SuperPowerId) + 1;
    superPowerXml.SuperPowerLists.Add(superPower);
    XmlSerialize(superPowerXml, xmlSuperPower);

    }
    else
    {
    superPower.ErrID = 1;
    superPower.ErrText = "SuperPowerId cannot be zero.";
    }

    }
    else
    {
    superPower = new SuperPower(){
    ErrID = 1,
    ErrText = "SuperPower cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(superPower);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superPower;
    }

    public SuperPower UpdateSuperPower(SuperPower superPower)
    {

    try
    {
    if(superPower != null)
    {
    if(superPower.SuperPowerId != 0)
    {

    SuperPowerXml superPowerXml = XmlDeserialize<SuperPowerXml>(xmlSuperPower);

    if (superPowerXml.SuperPowerLists == null)
    {
    superPowerXml.SuperPowerLists = new List<SuperPower>();
    }

    foreach (SuperPower _superPower in superPowerXml.SuperPowerLists)
    {
    if (_superPower.SuperPowerId == superPower.SuperPowerId)
    {
    _superPower.Power_name = superPower.Power_name;
_superPower.SuperPowerActiveYesNo = superPower.SuperPowerActiveYesNo;

    _superPower.UpdateUserName = superPower.UpdateUserName;
    _superPower.UpdateFullName = superPower.UpdateFullName;
    _superPower.UpdateDate = superPower.UpdateDate;
    XmlSerialize(superPowerXml, xmlSuperPower);
    break;
    }
    }

    }
    else
    {
    superPower.ErrID = 1;
    superPower.ErrText = "SuperPowerId cannot be zero.";
    }

    }
    else
    {
    superPower = new SuperPower(){
    ErrID = 1,
    ErrText = "SuperPower cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(superPower);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superPower;
    }

    public SuperPower DeleteSuperPower(int superPowerId, SuperPower superPower)
    {

    try
    {

    if(superPower != null)
    {
    if(superPowerId != 0)
    {

    SuperPowerXml superPowerXml = XmlDeserialize<SuperPowerXml>(xmlSuperPower);

    if (superPowerXml.SuperPowerLists == null)
    {
    superPowerXml.SuperPowerLists = new List<SuperPower>();
    }

    superPowerXml.SuperPowerLists.RemoveAll(x => x.SuperPowerId == superPowerId);
    XmlSerialize(superPowerXml, xmlSuperPower);

    superPower.DeleteTrueFalse = true;

    }
    else
    {
    superPower.ErrID = 1;
    superPower.ErrText = "superPowerId cannot be zero.";
    }
    }
    else
    {
    superPower = new SuperPower(){
    ErrID = 1,
    ErrText = "SuperPower cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(superPower);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superPower;
    }

    private void XmlErrors(SuperPower superPower)
    {
    superPower.ErrID = 1;
    superPower.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  