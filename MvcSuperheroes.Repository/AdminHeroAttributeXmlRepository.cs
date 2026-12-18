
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

    
    public partial class AdminHeroAttributeXmlRepository : SerializeDeserializeXmlRepository, IHeroAttributeRepository
    {

    #region AdminHeroAttributeXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlHeroAttribute;

    public AdminHeroAttributeXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlHeroAttribute = xmlFolder + "\\HeroAttributeXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlHeroAttribute))
    {
    File.WriteAllText(xmlHeroAttribute, "<?xml version=\"1.0\" encoding=\"utf-8\"?><HeroAttributeXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><HeroAttributeLists></HeroAttributeLists></HeroAttributeXml>");
    }


    }

    public IEnumerable<HeroAttribute> GetHeroAttributes()
    {
    List<HeroAttribute> heroAttributeLists = new List<HeroAttribute>();

    try
    {
    HeroAttributeXml heroAttributeXml = XmlDeserialize<HeroAttributeXml>(xmlHeroAttribute);
    heroAttributeLists = heroAttributeXml.HeroAttributeLists;
    heroAttributeLists.Sort((u1, u2) => u1.HeroAttributeId.CompareTo(u2.HeroAttributeId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return heroAttributeLists;
    }

    public HeroAttribute GetHeroAttributeById(int heroAttributeId)
    {
    HeroAttribute heroAttribute = new HeroAttribute();

    try
    {

    if(heroAttributeId != 0)
    {

    List<HeroAttribute> heroAttributeLists = new List<HeroAttribute>();

    HeroAttributeXml heroAttributeXml = XmlDeserialize<HeroAttributeXml>(xmlHeroAttribute);
    heroAttributeLists = heroAttributeXml.HeroAttributeLists.Where(a => a.HeroAttributeId == heroAttributeId).ToList();
    heroAttributeLists.Sort((u1, u2) => u1.HeroAttributeId.CompareTo(u2.HeroAttributeId));
    heroAttribute = heroAttributeLists.FirstOrDefault();

    }
    else
    {
    heroAttribute.ErrID = 1;
    heroAttribute.ErrText = "heroAttributeId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(heroAttribute);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return heroAttribute;
    }

    public HeroAttribute InsertHeroAttribute(HeroAttribute heroAttribute)
    {

    try
    {
    if(heroAttribute != null)
    {
    if(heroAttribute.HeroAttributeId != 0)
    {

    HeroAttributeXml heroAttributeXml = XmlDeserialize<HeroAttributeXml>(xmlHeroAttribute);

    if (heroAttributeXml.HeroAttributeLists == null)
    {
    heroAttributeXml.HeroAttributeLists = new List<HeroAttribute>();
    }

    heroAttributeXml.HeroAttributeLists.Sort((u1, u2) => u1.HeroAttributeId.CompareTo(u2.HeroAttributeId));
    heroAttribute.HeroAttributeId = heroAttributeXml.HeroAttributeLists.Count == 0 ? 1 : heroAttributeXml.HeroAttributeLists.Max(x => x.HeroAttributeId) + 1;
    heroAttributeXml.HeroAttributeLists.Add(heroAttribute);
    XmlSerialize(heroAttributeXml, xmlHeroAttribute);

    }
    else
    {
    heroAttribute.ErrID = 1;
    heroAttribute.ErrText = "HeroAttributeId cannot be zero.";
    }

    }
    else
    {
    heroAttribute = new HeroAttribute(){
    ErrID = 1,
    ErrText = "HeroAttribute cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(heroAttribute);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return heroAttribute;
    }

    public HeroAttribute UpdateHeroAttribute(HeroAttribute heroAttribute)
    {

    try
    {
    if(heroAttribute != null)
    {
    if(heroAttribute.HeroAttributeId != 0)
    {

    HeroAttributeXml heroAttributeXml = XmlDeserialize<HeroAttributeXml>(xmlHeroAttribute);

    if (heroAttributeXml.HeroAttributeLists == null)
    {
    heroAttributeXml.HeroAttributeLists = new List<HeroAttribute>();
    }

    foreach (HeroAttribute _heroAttribute in heroAttributeXml.HeroAttributeLists)
    {
    if (_heroAttribute.HeroAttributeId == heroAttribute.HeroAttributeId)
    {
    _heroAttribute.Hero_id = heroAttribute.Hero_id;
_heroAttribute.Attribute_id = heroAttribute.Attribute_id;
_heroAttribute.Attribute_value = heroAttribute.Attribute_value;
_heroAttribute.HeroAttributeActiveYesNo = heroAttribute.HeroAttributeActiveYesNo;

    _heroAttribute.UpdateUserName = heroAttribute.UpdateUserName;
    _heroAttribute.UpdateFullName = heroAttribute.UpdateFullName;
    _heroAttribute.UpdateDate = heroAttribute.UpdateDate;
    XmlSerialize(heroAttributeXml, xmlHeroAttribute);
    break;
    }
    }

    }
    else
    {
    heroAttribute.ErrID = 1;
    heroAttribute.ErrText = "HeroAttributeId cannot be zero.";
    }

    }
    else
    {
    heroAttribute = new HeroAttribute(){
    ErrID = 1,
    ErrText = "HeroAttribute cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(heroAttribute);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return heroAttribute;
    }

    public HeroAttribute DeleteHeroAttribute(int heroAttributeId, HeroAttribute heroAttribute)
    {

    try
    {

    if(heroAttribute != null)
    {
    if(heroAttributeId != 0)
    {

    HeroAttributeXml heroAttributeXml = XmlDeserialize<HeroAttributeXml>(xmlHeroAttribute);

    if (heroAttributeXml.HeroAttributeLists == null)
    {
    heroAttributeXml.HeroAttributeLists = new List<HeroAttribute>();
    }

    heroAttributeXml.HeroAttributeLists.RemoveAll(x => x.HeroAttributeId == heroAttributeId);
    XmlSerialize(heroAttributeXml, xmlHeroAttribute);

    heroAttribute.DeleteTrueFalse = true;

    }
    else
    {
    heroAttribute.ErrID = 1;
    heroAttribute.ErrText = "heroAttributeId cannot be zero.";
    }
    }
    else
    {
    heroAttribute = new HeroAttribute(){
    ErrID = 1,
    ErrText = "HeroAttribute cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(heroAttribute);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return heroAttribute;
    }

    private void XmlErrors(HeroAttribute heroAttribute)
    {
    heroAttribute.ErrID = 1;
    heroAttribute.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  