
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


    public partial class AdminViewSuperHeroXmlRepository : SerializeDeserializeXmlRepository, IViewSuperHeroRepository, IViewSuperHeroXmlRepository
    {

        #region AdminViewSuperHeroXmlRepository

        private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
        private string xmlSuperHero;
        private string xmlSuperHeroApprove;
        private string xmlSuperHeroLog;
        private string xmlUserInfoCompany;
        private string xmlUserInfoUserInfoCompanyXref;
        private string xmlUserInfoStatus;
        private string xmlGender;
        private string xmlRace;
        private string xmlPublisher;
        private string xmlAlignment;
        private string xmlColour;

        public AdminViewSuperHeroXmlRepository()
        {
            string xmlFolder = urlMapPath + "\\Xml";

            if (!Directory.Exists(xmlFolder))
                Directory.CreateDirectory(xmlFolder);

            xmlSuperHero = xmlFolder + "\\SuperHeroXml.xml";
            if (!File.Exists(xmlSuperHero))
            {
                File.WriteAllText(xmlSuperHero, "<?xml version=\"1.0\" encoding=\"utf-8\"?><SuperHeroXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><ViewSuperHeroLists></ViewSuperHeroLists></SuperHeroXml>");
            }

            xmlSuperHeroApprove = xmlFolder + "\\SuperHeroApproveXml.xml";
            if (!File.Exists(xmlSuperHeroApprove))
            {
                File.WriteAllText(xmlSuperHeroApprove, "<?xml version=\"1.0\" encoding=\"utf-8\"?><SuperHeroApproveXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><SuperHeroApproveLists></SuperHeroApproveLists></SuperHeroApproveXml>");
            }

            xmlSuperHeroLog = xmlFolder + "\\SuperHeroLogXml.xml";
            if (!File.Exists(xmlSuperHeroLog))
            {
                File.WriteAllText(xmlSuperHeroLog, "<?xml version=\"1.0\" encoding=\"utf-8\"?><SuperHeroLogXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><SuperHeroLogLists></SuperHeroLogLists></SuperHeroLogXml>");
            }

            xmlUserInfoCompany = xmlFolder + "\\UserInfoCompanyXml.xml";
            if (!System.IO.File.Exists(xmlUserInfoCompany))
            {
                System.IO.File.WriteAllText(xmlUserInfoCompany, "<?xml version=\"1.0\" encoding=\"utf-8\"?><UserInfoCompanyXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><UserInfoCompanyLists></UserInfoCompanyLists></UserInfoCompanyXml>");
            }

            xmlUserInfoUserInfoCompanyXref = xmlFolder + "\\UserInfoUserInfoCompanyXrefXml.xml";
            if (!System.IO.File.Exists(xmlUserInfoUserInfoCompanyXref))
            {
                System.IO.File.WriteAllText(xmlUserInfoUserInfoCompanyXref, "<?xml version=\"1.0\" encoding=\"utf-8\"?><UserInfoUserInfoCompanyXrefXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><UserInfoUserInfoCompanyXrefLists></UserInfoUserInfoCompanyXrefLists></UserInfoUserInfoCompanyXrefXml>");
            }

            xmlUserInfoStatus = xmlFolder + "\\UserInfoStatusXml.xml";
            if (!System.IO.File.Exists(xmlUserInfoStatus))
            {
                System.IO.File.WriteAllText(xmlUserInfoStatus, "<?xml version=\"1.0\" encoding=\"utf-8\"?><UserInfoStatusXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><UserInfoStatusLists></UserInfoStatusLists></UserInfoStatusXml>");
            }

            xmlGender = xmlFolder + "\\GenderXml.xml";
            if (!File.Exists(xmlGender))
            {
                File.WriteAllText(xmlGender, "<?xml version=\"1.0\" encoding=\"utf-8\"?><GenderXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><GenderLists></GenderLists></GenderXml>");
            }

            xmlRace = xmlFolder + "\\RaceXml.xml";
            if (!File.Exists(xmlRace))
            {
                File.WriteAllText(xmlRace, "<?xml version=\"1.0\" encoding=\"utf-8\"?><RaceXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><RaceLists></RaceLists></RaceXml>");
            }

            xmlPublisher = xmlFolder + "\\PublisherXml.xml";
            if (!File.Exists(xmlPublisher))
            {
                File.WriteAllText(xmlPublisher, "<?xml version=\"1.0\" encoding=\"utf-8\"?><PublisherXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><PublisherLists></PublisherLists></PublisherXml>");
            }

            xmlAlignment = xmlFolder + "\\AlignmentXml.xml";
            if (!File.Exists(xmlAlignment))
            {
                File.WriteAllText(xmlAlignment, "<?xml version=\"1.0\" encoding=\"utf-8\"?><AlignmentXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><AlignmentLists></AlignmentLists></AlignmentXml>");
            }

            xmlColour = xmlFolder + "\\ColourXml.xml";
            if (!File.Exists(xmlColour))
            {
                File.WriteAllText(xmlColour, "<?xml version=\"1.0\" encoding=\"utf-8\"?><ColourXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><ColourLists></ColourLists></ColourXml>");
            }


        }

        public IEnumerable<ViewSuperHero> GetViewSuperHeros(int userInfoID)
        {
            List<ViewSuperHero> viewSuperHeroLists = new List<ViewSuperHero>();
            try
            {
                if (userInfoID != 0)
                {

                    List<UserInfoCompany> userInfoCompanyLists = new List<UserInfoCompany>();
                    List<UserInfoUserInfoCompanyXref> userInfoUserInfoCompanyXrefLists = new List<UserInfoUserInfoCompanyXref>();
                    List<UserInfoStatus> userInfoStatusLists = new List<UserInfoStatus>();
                    List<SuperHero> vSuperHeroLists = new List<SuperHero>();

                    UserInfoCompanyXml userInfoCompanyXml = XmlDeserialize<UserInfoCompanyXml>(xmlUserInfoCompany);
                    userInfoCompanyLists = userInfoCompanyXml.UserInfoCompanyLists.ToList();

                    UserInfoUserInfoCompanyXrefXml userInfoUserInfoCompanyXrefXml = XmlDeserialize<UserInfoUserInfoCompanyXrefXml>(xmlUserInfoUserInfoCompanyXref);
                    userInfoUserInfoCompanyXrefLists = userInfoUserInfoCompanyXrefXml.UserInfoUserInfoCompanyXrefLists.ToList();

                    UserInfoStatusXml userInfoStatusXml = XmlDeserialize<UserInfoStatusXml>(xmlUserInfoStatus);
                    userInfoStatusLists = userInfoStatusXml.UserInfoStatusLists.ToList();

                    SuperHeroXml superheroXml = XmlDeserialize<SuperHeroXml>(xmlSuperHero);
                    vSuperHeroLists = superheroXml.SuperHeroLists.ToList();

                    List<Gender> genderLists = new List<Gender>();
                    GenderXml genderXml = XmlDeserialize<GenderXml>(xmlGender);
                    genderLists = genderXml.GenderLists;

                    List<Race> raceLists = new List<Race>();
                    RaceXml raceXml = XmlDeserialize<RaceXml>(xmlRace);
                    raceLists = raceXml.RaceLists;

                    List<Publisher> publisherLists = new List<Publisher>();
                    PublisherXml publisherXml = XmlDeserialize<PublisherXml>(xmlPublisher);
                    publisherLists = publisherXml.PublisherLists;

                    List<Alignment> alignmentLists = new List<Alignment>();
                    AlignmentXml alignmentXml = XmlDeserialize<AlignmentXml>(xmlAlignment);
                    alignmentLists = alignmentXml.AlignmentLists;

                    List<Colour> colourLists = new List<Colour>();
                    ColourXml colourXml = XmlDeserialize<ColourXml>(xmlColour);
                    colourLists = colourXml.ColourLists;


                    var vViewSuperHeroLists =
                    (from VSuperHero in vSuperHeroLists
                     join UUC in userInfoUserInfoCompanyXrefLists on VSuperHero.SuperHeroUserInfoCompanyID equals UUC.UserInfoCompanyID
                     join UC in userInfoCompanyLists on UUC.UserInfoCompanyID equals UC.UserInfoCompanyID
                     join US in userInfoStatusLists on VSuperHero.SuperHeroUserInfoStatusID equals US.UserInfoStatusID
                     join G in genderLists on VSuperHero.Gender_id equals G.GenderId
                     join R in raceLists on VSuperHero.Race_id equals R.RaceId
                     join P in publisherLists on VSuperHero.Publisher_id equals P.PublisherId
                     join A in alignmentLists on VSuperHero.Alignment_id equals A.AlignmentId
                     join EC in colourLists on VSuperHero.Eye_colour_id equals EC.ColourId
                     join HC in colourLists on VSuperHero.Hair_colour_id equals HC.ColourId
                     join SC in colourLists on VSuperHero.Skin_colour_id equals SC.ColourId
                     where UUC.UserInfoID == userInfoID
                     orderby VSuperHero.SuperHeroId
                     select new ViewSuperHero()
                     {
                         SuperHeroId = VSuperHero.SuperHeroId,
                         SuperHeroUserInfoStatusID = VSuperHero.SuperHeroUserInfoStatusID,
                         SuperHeroUserInfoCompanyID = VSuperHero.SuperHeroUserInfoCompanyID,
                         SuperHero_name = VSuperHero.SuperHero_name,
                         Full_name = VSuperHero.Full_name,
                         Gender_id = VSuperHero.Gender_id,
                         Eye_colour_id = VSuperHero.Eye_colour_id,
                         Hair_colour_id = VSuperHero.Hair_colour_id,
                         Skin_colour_id = VSuperHero.Skin_colour_id,
                         Race_id = VSuperHero.Race_id,
                         Publisher_id = VSuperHero.Publisher_id,
                         Alignment_id = VSuperHero.Alignment_id,
                         Height_cm = VSuperHero.Height_cm,
                         Weight_kg = VSuperHero.Weight_kg,
                         SuperHeroActiveYesNo = VSuperHero.SuperHeroActiveYesNo,

                         UserInfoStatusName = US.UserInfoStatusName,
                         UserInfoCompanyName = UC.UserInfoCompanyName,
                         GenderName = G.GenderName,
                         RaceName = R.RaceName,
                         Publisher_name = P.Publisher_name,
                         AlignmentName = A.AlignmentName,
                         EyeColourName = EC.ColourName,
                         HairColourName = HC.ColourName,
                         SkinColourName = SC.ColourName

                     });

                    viewSuperHeroLists = vViewSuperHeroLists.ToList();

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewSuperHeroLists;
        }

        public IEnumerable<SuperHeroApprove> GetViewSuperHeroApprovesById(int superHeroId)
        {

            List<SuperHeroApprove> superheroApproveLists = new List<SuperHeroApprove>();

            try
            {
                if (superHeroId != 0)
                {

                    SuperHeroApproveXml superheroApproveXml = XmlDeserialize<SuperHeroApproveXml>(xmlSuperHeroApprove);
                    superheroApproveLists = superheroApproveXml.SuperHeroApproveLists.Where(a => a.SuperHeroId == superHeroId).ToList();
                    superheroApproveLists.Sort((u1, u2) => u1.SuperHeroApproveID.CompareTo(u2.SuperHeroApproveID));

                    int x = 0;
                    foreach (var superheroApprove in superheroApproveLists)
                    {
                        superheroApprove.SuperHeroApproveID = ++x;
                    }

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return superheroApproveLists;

        }

        public IEnumerable<SuperHeroLog> GetViewSuperHeroLogsById(int superHeroId)
        {

            List<SuperHeroLog> superheroLogLists = new List<SuperHeroLog>();

            try
            {
                if (superHeroId != 0)
                {


                    SuperHeroLogXml superheroLogXml = XmlDeserialize<SuperHeroLogXml>(xmlSuperHeroLog);
                    superheroLogLists = superheroLogXml.SuperHeroLogLists.Where(a => a.SuperHeroId == superHeroId).ToList();
                    superheroLogLists.Sort((u1, u2) => u1.SuperHeroLogID.CompareTo(u2.SuperHeroLogID));

                    int y = 0;
                    foreach (var superheroLog in superheroLogLists)
                    {
                        superheroLog.SuperHeroLogID = ++y;
                    }

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return superheroLogLists;

        }

        public IEnumerable<UserInfoUserInfoCompanyXref> GetLoadUserInfoUserInfoCompanyXrefsById(int userInfoID)
        {
            IEnumerable<UserInfoUserInfoCompanyXref> userInfoUserInfoCompanyXrefList = new List<UserInfoUserInfoCompanyXref>();

            if (userInfoID != 0)
            {
                LoadUserInfoXmlStringRepository loadUserInfoXmlStringRepository = new LoadUserInfoXmlStringRepository();
                userInfoUserInfoCompanyXrefList = loadUserInfoXmlStringRepository.GetLoadUserInfoUserInfoCompanyXrefsById(userInfoID);
            }

            return userInfoUserInfoCompanyXrefList;

        }


        public ViewSuperHero GetViewSuperHeroById(int superHeroId)
        {
            ViewSuperHero viewSuperHero = new ViewSuperHero();

            try
            {
                if (superHeroId != 0)
                {

                    List<UserInfoCompany> userInfoCompanyLists = new List<UserInfoCompany>();
                    List<UserInfoUserInfoCompanyXref> userInfoUserInfoCompanyXrefLists = new List<UserInfoUserInfoCompanyXref>();
                    List<UserInfoStatus> userInfoStatusLists = new List<UserInfoStatus>();
                    List<SuperHero> vSuperHeroLists = new List<SuperHero>();

                    UserInfoCompanyXml userInfoCompanyXml = XmlDeserialize<UserInfoCompanyXml>(xmlUserInfoCompany);
                    userInfoCompanyLists = userInfoCompanyXml.UserInfoCompanyLists.ToList();

                    UserInfoUserInfoCompanyXrefXml userInfoUserInfoCompanyXrefXml = XmlDeserialize<UserInfoUserInfoCompanyXrefXml>(xmlUserInfoUserInfoCompanyXref);
                    userInfoUserInfoCompanyXrefLists = userInfoUserInfoCompanyXrefXml.UserInfoUserInfoCompanyXrefLists.ToList();

                    UserInfoStatusXml userInfoStatusXml = XmlDeserialize<UserInfoStatusXml>(xmlUserInfoStatus);
                    userInfoStatusLists = userInfoStatusXml.UserInfoStatusLists.ToList();

                    SuperHeroXml superheroXml = XmlDeserialize<SuperHeroXml>(xmlSuperHero);
                    vSuperHeroLists = superheroXml.SuperHeroLists.ToList();

                    List<Gender> genderLists = new List<Gender>();
                    GenderXml genderXml = XmlDeserialize<GenderXml>(xmlGender);
                    genderLists = genderXml.GenderLists;

                    List<Race> raceLists = new List<Race>();
                    RaceXml raceXml = XmlDeserialize<RaceXml>(xmlRace);
                    raceLists = raceXml.RaceLists;

                    List<Publisher> publisherLists = new List<Publisher>();
                    PublisherXml publisherXml = XmlDeserialize<PublisherXml>(xmlPublisher);
                    publisherLists = publisherXml.PublisherLists;

                    List<Alignment> alignmentLists = new List<Alignment>();
                    AlignmentXml alignmentXml = XmlDeserialize<AlignmentXml>(xmlAlignment);
                    alignmentLists = alignmentXml.AlignmentLists;

                    List<Colour> colourLists = new List<Colour>();
                    ColourXml colourXml = XmlDeserialize<ColourXml>(xmlColour);
                    colourLists = colourXml.ColourLists;


                    var vViewSuperHeroLists =
                    (from VSuperHero in vSuperHeroLists
                     join UUC in userInfoUserInfoCompanyXrefLists on VSuperHero.SuperHeroUserInfoCompanyID equals UUC.UserInfoCompanyID
                     join UC in userInfoCompanyLists on UUC.UserInfoCompanyID equals UC.UserInfoCompanyID
                     join US in userInfoStatusLists on VSuperHero.SuperHeroUserInfoStatusID equals US.UserInfoStatusID
                     join G in genderLists on VSuperHero.Gender_id equals G.GenderId
                     join R in raceLists on VSuperHero.Race_id equals R.RaceId
                     join P in publisherLists on VSuperHero.Publisher_id equals P.PublisherId
                     join A in alignmentLists on VSuperHero.Alignment_id equals A.AlignmentId
                     join EC in colourLists on VSuperHero.Eye_colour_id equals EC.ColourId
                     join HC in colourLists on VSuperHero.Hair_colour_id equals HC.ColourId
                     join SC in colourLists on VSuperHero.Skin_colour_id equals SC.ColourId
                     where VSuperHero.SuperHeroId == superHeroId
                     select new ViewSuperHero()
                     {
                         SuperHeroId = VSuperHero.SuperHeroId,
                         SuperHeroUserInfoStatusID = VSuperHero.SuperHeroUserInfoStatusID,
                         SuperHeroUserInfoCompanyID = VSuperHero.SuperHeroUserInfoCompanyID,
                         SuperHero_name = VSuperHero.SuperHero_name,
                         Full_name = VSuperHero.Full_name,
                         Gender_id = VSuperHero.Gender_id,
                         Eye_colour_id = VSuperHero.Eye_colour_id,
                         Hair_colour_id = VSuperHero.Hair_colour_id,
                         Skin_colour_id = VSuperHero.Skin_colour_id,
                         Race_id = VSuperHero.Race_id,
                         Publisher_id = VSuperHero.Publisher_id,
                         Alignment_id = VSuperHero.Alignment_id,
                         Height_cm = VSuperHero.Height_cm,
                         Weight_kg = VSuperHero.Weight_kg,
                         SuperHeroActiveYesNo = VSuperHero.SuperHeroActiveYesNo,

                         UserInfoStatusName = US.UserInfoStatusName,
                         UserInfoCompanyName = UC.UserInfoCompanyName,
                         GenderName = G.GenderName,
                         RaceName = R.RaceName,
                         Publisher_name = P.Publisher_name,
                         AlignmentName = A.AlignmentName,
                         EyeColourName = EC.ColourName,
                         HairColourName = HC.ColourName,
                         SkinColourName = SC.ColourName

                     });

                    viewSuperHero = vViewSuperHeroLists.FirstOrDefault();

                }
                else
                {
                    viewSuperHero.ErrID = 1;
                    viewSuperHero.ErrText = "superHeroId cannot be zero.";
                }

            }
            catch (Exception exception)
            {
                XmlErrors(viewSuperHero);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewSuperHero;
        }

        public ViewSuperHero InsertViewSuperHero(ViewSuperHero viewSuperHero)
        {

            try
            {
                if (viewSuperHero != null)
                {
                    if (viewSuperHero.SuperHeroId != 0)
                    {

                        SuperHeroXml superheroXml = XmlDeserialize<SuperHeroXml>(xmlSuperHero);

                        if (superheroXml.SuperHeroLists == null)
                        {
                            superheroXml.SuperHeroLists = new List<SuperHero>();
                        }
                        superheroXml.SuperHeroLists.Sort((u1, u2) => u1.SuperHeroId.CompareTo(u2.SuperHeroId));

                        viewSuperHero.SuperHeroId = superheroXml.SuperHeroLists.Count == 0 ? 1 : superheroXml.SuperHeroLists.Max(x => x.SuperHeroId) + 1;

                        SuperHero superhero = new SuperHero()
                        {
                            SuperHeroId = viewSuperHero.SuperHeroId,
                            SuperHeroUserInfoStatusID = viewSuperHero.SuperHeroUserInfoStatusID,
                            SuperHeroUserInfoCompanyID = viewSuperHero.SuperHeroUserInfoCompanyID,
                            SuperHero_name = viewSuperHero.SuperHero_name,
                            Full_name = viewSuperHero.Full_name,
                            Gender_id = viewSuperHero.Gender_id,
                            Eye_colour_id = viewSuperHero.Eye_colour_id,
                            Hair_colour_id = viewSuperHero.Hair_colour_id,
                            Skin_colour_id = viewSuperHero.Skin_colour_id,
                            Race_id = viewSuperHero.Race_id,
                            Publisher_id = viewSuperHero.Publisher_id,
                            Alignment_id = viewSuperHero.Alignment_id,
                            Height_cm = viewSuperHero.Height_cm,
                            Weight_kg = viewSuperHero.Weight_kg,
                            SuperHeroActiveYesNo = viewSuperHero.SuperHeroActiveYesNo,

                        };

                        superheroXml.SuperHeroLists.Add(superhero);
                        XmlSerialize(superheroXml, xmlSuperHero);

                        InsertViewSuperHeroLogXml(viewSuperHero.SuperHeroId, "Created");

                    }
                    else
                    {
                        viewSuperHero.ErrID = 1;
                        viewSuperHero.ErrText = "SuperHeroId cannot be zero.";
                    }

                }
                else
                {
                    viewSuperHero = new ViewSuperHero()
                    {
                        ErrID = 1,
                        ErrText = "ViewSuperHero cannot be null."
                    };
                }

            }
            catch (Exception exception)
            {
                XmlErrors(viewSuperHero);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewSuperHero;
        }

        public ViewSuperHero UpdateViewSuperHero(ViewSuperHero viewSuperHero)
        {

            try
            {
                if (viewSuperHero != null)
                {

                    if (viewSuperHero.SuperHeroId != 0)
                    {

                        SuperHeroXml superheroXml = XmlDeserialize<SuperHeroXml>(xmlSuperHero);

                        if (superheroXml.SuperHeroLists == null)
                        {
                            superheroXml.SuperHeroLists = new List<SuperHero>();
                        }

                        foreach (var superhero in superheroXml.SuperHeroLists)
                        {
                            if (superhero.SuperHeroId == viewSuperHero.SuperHeroId)
                            {
                                superhero.SuperHeroUserInfoStatusID = viewSuperHero.SuperHeroUserInfoStatusID;
                                superhero.SuperHeroUserInfoCompanyID = viewSuperHero.SuperHeroUserInfoCompanyID;
                                superhero.SuperHero_name = viewSuperHero.SuperHero_name;
                                superhero.Full_name = viewSuperHero.Full_name;
                                superhero.Gender_id = viewSuperHero.Gender_id;
                                superhero.Eye_colour_id = viewSuperHero.Eye_colour_id;
                                superhero.Hair_colour_id = viewSuperHero.Hair_colour_id;
                                superhero.Skin_colour_id = viewSuperHero.Skin_colour_id;
                                superhero.Race_id = viewSuperHero.Race_id;
                                superhero.Publisher_id = viewSuperHero.Publisher_id;
                                superhero.Alignment_id = viewSuperHero.Alignment_id;
                                superhero.Height_cm = viewSuperHero.Height_cm;
                                superhero.Weight_kg = viewSuperHero.Weight_kg;
                                superhero.SuperHeroActiveYesNo = viewSuperHero.SuperHeroActiveYesNo;

                                superhero.UpdateUserName = viewSuperHero.UpdateUserName;
                                superhero.UpdateFullName = viewSuperHero.UpdateFullName;
                                superhero.UpdateDate = viewSuperHero.UpdateDate;

                                XmlSerialize(superheroXml, xmlSuperHero);
                                InsertViewSuperHeroLogXml(viewSuperHero.SuperHeroId, Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Created));
                                break;
                            }
                        }
                    }
                    else
                    {
                        viewSuperHero.ErrID = 1;
                        viewSuperHero.ErrText = "SuperHeroId cannot be zero.";
                    }

                }
                else
                {
                    viewSuperHero = new ViewSuperHero()
                    {
                        ErrID = 1,
                        ErrText = "ViewSuperHero cannot be null."
                    };
                }

            }
            catch (Exception exception)
            {
                XmlErrors(viewSuperHero);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewSuperHero;
        }

        public ViewSuperHero SignedUnsignedUpdateViewSuperHero(ViewSuperHero viewSuperHero)
        {

            try
            {
                if (viewSuperHero != null)
                {
                    if (viewSuperHero.SuperHeroId != 0)
                    {

                        SuperHeroXml superheroXml = XmlDeserialize<SuperHeroXml>(xmlSuperHero);

                        if (superheroXml.SuperHeroLists == null)
                        {
                            superheroXml.SuperHeroLists = new List<SuperHero>();
                        }

                        foreach (var superhero in superheroXml.SuperHeroLists)
                        {
                            if (superhero.SuperHeroId == viewSuperHero.SuperHeroId)
                            {

                                string noteMessage = Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Signed);

                                noteMessage = viewSuperHero.SuperHeroUserInfoStatusID == (int)EnumUserInfoStatus.Unsigned ? Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Unsigned) : noteMessage;

                                if (viewSuperHero.SuperHeroUserInfoStatusID == (int)EnumUserInfoStatus.Unsigned)
                                {
                                    viewSuperHero.SuperHeroUserInfoStatusID = (int)EnumUserInfoStatus.Created;
                                }

                                superhero.SuperHeroUserInfoStatusID = viewSuperHero.SuperHeroUserInfoStatusID;
                                superhero.SuperHeroUserInfoCompanyID = viewSuperHero.SuperHeroUserInfoCompanyID;
                                superhero.SuperHero_name = viewSuperHero.SuperHero_name;
                                superhero.Full_name = viewSuperHero.Full_name;
                                superhero.Gender_id = viewSuperHero.Gender_id;
                                superhero.Eye_colour_id = viewSuperHero.Eye_colour_id;
                                superhero.Hair_colour_id = viewSuperHero.Hair_colour_id;
                                superhero.Skin_colour_id = viewSuperHero.Skin_colour_id;
                                superhero.Race_id = viewSuperHero.Race_id;
                                superhero.Publisher_id = viewSuperHero.Publisher_id;
                                superhero.Alignment_id = viewSuperHero.Alignment_id;
                                superhero.Height_cm = viewSuperHero.Height_cm;
                                superhero.Weight_kg = viewSuperHero.Weight_kg;
                                superhero.SuperHeroActiveYesNo = viewSuperHero.SuperHeroActiveYesNo;

                                superhero.UpdateUserName = viewSuperHero.UpdateUserName;
                                superhero.UpdateFullName = viewSuperHero.UpdateFullName;
                                superhero.UpdateDate = viewSuperHero.UpdateDate;

                                XmlSerialize(superheroXml, xmlSuperHero);
                                InsertViewSuperHeroLogXml(viewSuperHero.SuperHeroId, noteMessage);

                                viewSuperHero.NoteMessage = noteMessage;
                                break;
                            }
                        }
                    }
                    else
                    {
                        viewSuperHero.ErrID = 1;
                        viewSuperHero.ErrText = "SuperHeroId cannot be zero.";
                    }

                }
                else
                {
                    viewSuperHero = new ViewSuperHero()
                    {
                        ErrID = 1,
                        ErrText = "ViewSuperHero cannot be null."
                    };
                }

            }
            catch (Exception exception)
            {
                XmlErrors(viewSuperHero);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewSuperHero;
        }

        public ViewSuperHero ApproveCompeteRejectRevokeViewSuperHero(ViewSuperHero viewSuperHero, string noteMessage)
        {

            try
            {
                if (viewSuperHero != null)
                {
                    if (viewSuperHero.SuperHeroId != 0)
                    {

                        SuperHeroXml superheroXml = XmlDeserialize<SuperHeroXml>(xmlSuperHero);

                        if (superheroXml.SuperHeroLists == null)
                        {
                            superheroXml.SuperHeroLists = new List<SuperHero>();
                        }

                        foreach (var superhero in superheroXml.SuperHeroLists)
                        {
                            if (superhero.SuperHeroId == viewSuperHero.SuperHeroId)
                            {

                                if (viewSuperHero.SuperHeroUserInfoStatusID == (int)EnumUserInfoStatus.Approved || viewSuperHero.SuperHeroUserInfoStatusID == (int)EnumUserInfoStatus.Complete || viewSuperHero.SuperHeroUserInfoStatusID == (int)EnumUserInfoStatus.Rejected || viewSuperHero.SuperHeroUserInfoStatusID == (int)EnumUserInfoStatus.Revoked)
                                {
                                    string memoMessage = Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Approved);

                                    memoMessage = viewSuperHero.SuperHeroUserInfoStatusID == (int)EnumUserInfoStatus.Rejected ? Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Rejected) : viewSuperHero.SuperHeroUserInfoStatusID == (int)EnumUserInfoStatus.Complete ? Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Complete) : viewSuperHero.SuperHeroUserInfoStatusID == (int)EnumUserInfoStatus.Revoked ? Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Revoked) : memoMessage;

                                    if (!string.IsNullOrWhiteSpace(noteMessage))
                                    {
                                        memoMessage = memoMessage + " - " + noteMessage;
                                    }

                                    if (viewSuperHero.SuperHeroUserInfoStatusID == (int)EnumUserInfoStatus.Approved || viewSuperHero.SuperHeroUserInfoStatusID == (int)EnumUserInfoStatus.Complete || viewSuperHero.SuperHeroUserInfoStatusID == (int)EnumUserInfoStatus.Revoked)
                                    {
                                        superhero.SuperHeroUserInfoStatusID = viewSuperHero.SuperHeroUserInfoStatusID;
                                        superhero.UpdateUserName = viewSuperHero.UpdateUserName;
                                        superhero.UpdateFullName = viewSuperHero.UpdateFullName;
                                        superhero.UpdateDate = viewSuperHero.UpdateDate;
                                        XmlSerialize(superheroXml, xmlSuperHero);
                                        InsertViewSuperHeroApprove(viewSuperHero.SuperHeroId);
                                    }
                                    else if (viewSuperHero.SuperHeroUserInfoStatusID == (int)EnumUserInfoStatus.Rejected)
                                    {
                                        superhero.SuperHeroUserInfoStatusID = (int)EnumUserInfoStatus.Created;
                                        superhero.UpdateUserName = viewSuperHero.UpdateUserName;
                                        superhero.UpdateFullName = viewSuperHero.UpdateFullName;
                                        superhero.UpdateDate = viewSuperHero.UpdateDate;
                                        XmlSerialize(superheroXml, xmlSuperHero);
                                        DeleteViewSuperHeroApprove(viewSuperHero.SuperHeroId);
                                    }

                                    InsertViewSuperHeroLogXml(viewSuperHero.SuperHeroId, memoMessage);
                                    viewSuperHero.NoteMessage = memoMessage;
                                    break;
                                }

                            }
                        }

                    }
                    else
                    {
                        viewSuperHero.ErrID = 1;
                        viewSuperHero.ErrText = "SuperHeroId cannot be zero.";
                    }

                }
                else
                {
                    viewSuperHero = new ViewSuperHero()
                    {
                        ErrID = 1,
                        ErrText = "ViewSuperHero cannot be null."
                    };
                }

            }
            catch (Exception exception)
            {
                XmlErrors(viewSuperHero);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewSuperHero;

        }


        public ViewSuperHero DeleteViewSuperHero(int superHeroId, ViewSuperHero viewSuperHero)
        {

            try
            {
                if (viewSuperHero != null)
                {
                    if (superHeroId != 0)
                    {

                        SuperHeroApproveXml superheroApproveXml = XmlDeserialize<SuperHeroApproveXml>(xmlSuperHeroApprove);
                        if (superheroApproveXml.SuperHeroApproveLists == null)
                        {
                            superheroApproveXml.SuperHeroApproveLists = new List<SuperHeroApprove>();
                        }

                        SuperHeroLogXml superheroLogXml = XmlDeserialize<SuperHeroLogXml>(xmlSuperHeroLog);
                        if (superheroLogXml.SuperHeroLogLists == null)
                        {
                            superheroLogXml.SuperHeroLogLists = new List<SuperHeroLog>();
                        }

                        SuperHeroXml superheroXml = XmlDeserialize<SuperHeroXml>(xmlSuperHero);

                        if (superheroXml.SuperHeroLists == null)
                        {
                            superheroXml.SuperHeroLists = new List<SuperHero>();
                        }

                        superheroApproveXml.SuperHeroApproveLists.RemoveAll(x => x.SuperHeroId == superHeroId);
                        XmlSerialize(superheroApproveXml, xmlSuperHeroApprove);

                        superheroLogXml.SuperHeroLogLists.RemoveAll(x => x.SuperHeroId == superHeroId);
                        XmlSerialize(superheroLogXml, xmlSuperHeroLog);


                        superheroXml.SuperHeroLists.RemoveAll(x => x.SuperHeroId == superHeroId);
                        XmlSerialize(superheroXml, xmlSuperHero);

                        viewSuperHero.DeleteTrueFalse = true;

                    }
                    else
                    {
                        viewSuperHero.ErrID = 1;
                        viewSuperHero.ErrText = "superHeroId cannot be zero.";
                    }
                }
                else
                {
                    viewSuperHero = new ViewSuperHero()
                    {
                        ErrID = 1,
                        ErrText = "ViewSuperHero cannot be null."
                    };
                }

            }
            catch (Exception exception)
            {
                XmlErrors(viewSuperHero);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewSuperHero;
        }

        public SuperHeroApprove InsertViewSuperHeroApprove(int superHeroId)
        {

            SuperHeroApprove superheroApprove = new SuperHeroApprove();

            try
            {
                if (superHeroId != 0)
                {

                    SuperHeroApproveXml superheroApproveXml = XmlDeserialize<SuperHeroApproveXml>(xmlSuperHeroApprove);

                    if (superheroApproveXml.SuperHeroApproveLists == null)
                    {
                        superheroApproveXml.SuperHeroApproveLists = new List<SuperHeroApprove>();
                    }

                    superheroApproveXml.SuperHeroApproveLists.Sort((u1, u2) => u1.SuperHeroId.CompareTo(u2.SuperHeroId));

                    List<SuperHeroApprove> superheroApproveLists = superheroApproveXml.SuperHeroApproveLists.Where(a => a.UserInfoID == superheroApprove._UserInfoID).ToList();
                    if (superheroApproveLists.Count == 0)
                    {

                        superheroApprove.SuperHeroApproveID = superheroApproveXml.SuperHeroApproveLists.Count == 0 ? 1 : superheroApproveXml.SuperHeroApproveLists.Max(x => x.SuperHeroApproveID) + 1;
                        superheroApprove.SuperHeroId = superHeroId;
                        superheroApprove.UserInfoID = superheroApprove._UserInfoID;
                        superheroApprove.UserInfoJobTitle = superheroApprove._UserInfoJobTitle;
                        superheroApproveXml.SuperHeroApproveLists.Add(superheroApprove);
                        XmlSerialize(superheroApproveXml, xmlSuperHeroApprove);
                    }

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return superheroApprove;
        }

        public SuperHeroApprove DeleteViewSuperHeroApprove(int superHeroId)
        {

            SuperHeroApprove superheroApprove = new SuperHeroApprove();
            try
            {

                if (superHeroId != 0)
                {

                    SuperHeroApproveXml superheroApproveXml = XmlDeserialize<SuperHeroApproveXml>(xmlSuperHeroApprove);

                    if (superheroApproveXml.SuperHeroApproveLists == null)
                    {
                        superheroApproveXml.SuperHeroApproveLists = new List<SuperHeroApprove>();
                    }

                    superheroApproveXml.SuperHeroApproveLists.RemoveAll(x => x.SuperHeroId == superHeroId);
                    XmlSerialize(superheroApproveXml, xmlSuperHeroApprove);

                    superheroApprove.DeleteTrueFalse = true;

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return superheroApprove;
        }

        public SuperHeroLog InsertViewSuperHeroLogXml(int superHeroId, string memoMessage)
        {

            SuperHeroLog superheroLog = new SuperHeroLog();

            try
            {
                if (superHeroId != 0)
                {


                    SuperHeroLogXml superheroLogXml = XmlDeserialize<SuperHeroLogXml>(xmlSuperHeroLog);

                    if (superheroLogXml.SuperHeroLogLists == null)
                    {
                        superheroLogXml.SuperHeroLogLists = new List<SuperHeroLog>();
                    }

                    superheroLogXml.SuperHeroLogLists.Sort((u1, u2) => u1.SuperHeroId.CompareTo(u2.SuperHeroId));
                    superheroLog.SuperHeroLogID = superheroLogXml.SuperHeroLogLists.Count == 0 ? 1 : superheroLogXml.SuperHeroLogLists.Max(x => x.SuperHeroLogID) + 1;
                    superheroLog.SuperHeroId = superHeroId;
                    superheroLog.LogMessage = memoMessage;

                    superheroLogXml.SuperHeroLogLists.Add(superheroLog);
                    XmlSerialize(superheroLogXml, xmlSuperHeroLog);

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return superheroLog;
        }


        private void XmlErrors(ViewSuperHero viewSuperHero)
        {
            viewSuperHero.ErrID = 1;
            viewSuperHero.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
        }
        #endregion


    }


}
