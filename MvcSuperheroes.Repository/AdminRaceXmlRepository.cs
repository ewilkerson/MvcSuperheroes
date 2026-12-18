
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

    
    public partial class AdminRaceXmlRepository : SerializeDeserializeXmlRepository, IRaceRepository
    {

    #region AdminRaceXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlRace;

    public AdminRaceXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlRace = xmlFolder + "\\RaceXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlRace))
    {
    File.WriteAllText(xmlRace, "<?xml version=\"1.0\" encoding=\"utf-8\"?><RaceXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><RaceLists></RaceLists></RaceXml>");
    }


    }

    public IEnumerable<Race> GetRaces()
    {
    List<Race> raceLists = new List<Race>();

    try
    {
    RaceXml raceXml = XmlDeserialize<RaceXml>(xmlRace);
    raceLists = raceXml.RaceLists;
    raceLists.Sort((u1, u2) => u1.RaceId.CompareTo(u2.RaceId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return raceLists;
    }

    public Race GetRaceById(int raceId)
    {
    Race race = new Race();

    try
    {

    if(raceId != 0)
    {

    List<Race> raceLists = new List<Race>();

    RaceXml raceXml = XmlDeserialize<RaceXml>(xmlRace);
    raceLists = raceXml.RaceLists.Where(a => a.RaceId == raceId).ToList();
    raceLists.Sort((u1, u2) => u1.RaceId.CompareTo(u2.RaceId));
    race = raceLists.FirstOrDefault();

    }
    else
    {
    race.ErrID = 1;
    race.ErrText = "raceId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(race);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return race;
    }

    public Race InsertRace(Race race)
    {

    try
    {
    if(race != null)
    {
    if(race.RaceId != 0)
    {

    RaceXml raceXml = XmlDeserialize<RaceXml>(xmlRace);

    if (raceXml.RaceLists == null)
    {
    raceXml.RaceLists = new List<Race>();
    }

    raceXml.RaceLists.Sort((u1, u2) => u1.RaceId.CompareTo(u2.RaceId));
    race.RaceId = raceXml.RaceLists.Count == 0 ? 1 : raceXml.RaceLists.Max(x => x.RaceId) + 1;
    raceXml.RaceLists.Add(race);
    XmlSerialize(raceXml, xmlRace);

    }
    else
    {
    race.ErrID = 1;
    race.ErrText = "RaceId cannot be zero.";
    }

    }
    else
    {
    race = new Race(){
    ErrID = 1,
    ErrText = "Race cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(race);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return race;
    }

    public Race UpdateRace(Race race)
    {

    try
    {
    if(race != null)
    {
    if(race.RaceId != 0)
    {

    RaceXml raceXml = XmlDeserialize<RaceXml>(xmlRace);

    if (raceXml.RaceLists == null)
    {
    raceXml.RaceLists = new List<Race>();
    }

    foreach (Race _race in raceXml.RaceLists)
    {
    if (_race.RaceId == race.RaceId)
    {
    _race.RaceName = race.RaceName;
_race.RaceActiveYesNo = race.RaceActiveYesNo;

    _race.UpdateUserName = race.UpdateUserName;
    _race.UpdateFullName = race.UpdateFullName;
    _race.UpdateDate = race.UpdateDate;
    XmlSerialize(raceXml, xmlRace);
    break;
    }
    }

    }
    else
    {
    race.ErrID = 1;
    race.ErrText = "RaceId cannot be zero.";
    }

    }
    else
    {
    race = new Race(){
    ErrID = 1,
    ErrText = "Race cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(race);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return race;
    }

    public Race DeleteRace(int raceId, Race race)
    {

    try
    {

    if(race != null)
    {
    if(raceId != 0)
    {

    RaceXml raceXml = XmlDeserialize<RaceXml>(xmlRace);

    if (raceXml.RaceLists == null)
    {
    raceXml.RaceLists = new List<Race>();
    }

    raceXml.RaceLists.RemoveAll(x => x.RaceId == raceId);
    XmlSerialize(raceXml, xmlRace);

    race.DeleteTrueFalse = true;

    }
    else
    {
    race.ErrID = 1;
    race.ErrText = "raceId cannot be zero.";
    }
    }
    else
    {
    race = new Race(){
    ErrID = 1,
    ErrText = "Race cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(race);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return race;
    }

    private void XmlErrors(Race race)
    {
    race.ErrID = 1;
    race.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  