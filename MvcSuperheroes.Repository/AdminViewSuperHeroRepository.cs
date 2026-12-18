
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


    public partial class AdminViewSuperHeroRepository : IViewSuperHeroRepository
    {

        #region AdminViewSuperHeroRepository

        public IEnumerable<ViewSuperHero> GetViewSuperHeros(int userInfoID)
        {
            List<ViewSuperHero> viewSuperHeroLists = new List<ViewSuperHero>();

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (userInfoID != 0)
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add(name: "@UserInfoID", userInfoID);

                        using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetViewSuperHerosById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
                        {

                            while (reader.Read())
                            {
                                ViewSuperHero viewSuperHero = new ViewSuperHero();
                                if (reader["SuperHeroId"] != DBNull.Value)
                                    viewSuperHero.SuperHeroId = int.Parse(reader["SuperHeroId"].ToString());
                                if (reader["SuperHeroUserInfoStatusID"] != DBNull.Value)
                                    viewSuperHero.SuperHeroUserInfoStatusID = int.Parse(reader["SuperHeroUserInfoStatusID"].ToString());
                                if (reader["SuperHeroUserInfoCompanyID"] != DBNull.Value)
                                    viewSuperHero.SuperHeroUserInfoCompanyID = int.Parse(reader["SuperHeroUserInfoCompanyID"].ToString());
                                viewSuperHero.SuperHero_name = reader["SuperHero_name"].ToString();
                                viewSuperHero.Full_name = reader["Full_name"].ToString();
                                if (reader["Gender_id"] != DBNull.Value)
                                    viewSuperHero.Gender_id = int.Parse(reader["Gender_id"].ToString());
                                if (reader["Eye_colour_id"] != DBNull.Value)
                                    viewSuperHero.Eye_colour_id = int.Parse(reader["Eye_colour_id"].ToString());
                                if (reader["Hair_colour_id"] != DBNull.Value)
                                    viewSuperHero.Hair_colour_id = int.Parse(reader["Hair_colour_id"].ToString());
                                if (reader["Skin_colour_id"] != DBNull.Value)
                                    viewSuperHero.Skin_colour_id = int.Parse(reader["Skin_colour_id"].ToString());
                                if (reader["Race_id"] != DBNull.Value)
                                    viewSuperHero.Race_id = int.Parse(reader["Race_id"].ToString());
                                if (reader["Publisher_id"] != DBNull.Value)
                                    viewSuperHero.Publisher_id = int.Parse(reader["Publisher_id"].ToString());
                                if (reader["Alignment_id"] != DBNull.Value)
                                    viewSuperHero.Alignment_id = int.Parse(reader["Alignment_id"].ToString());
                                if (reader["Height_cm"] != DBNull.Value)
                                    viewSuperHero.Height_cm = int.Parse(reader["Height_cm"].ToString());
                                if (reader["Weight_kg"] != DBNull.Value)
                                    viewSuperHero.Weight_kg = int.Parse(reader["Weight_kg"].ToString());
                                if (reader["SuperHeroActiveYesNo"] != DBNull.Value)
                                    viewSuperHero.SuperHeroActiveYesNo = bool.Parse(reader["SuperHeroActiveYesNo"].ToString());
                                viewSuperHero.UserInfoCompanyName = reader["UserInfoCompanyName"].ToString();
                                viewSuperHero.UserInfoStatusName = reader["UserInfoStatusName"].ToString();
                                viewSuperHero.GenderName = reader["GenderName"].ToString();
                                viewSuperHero.RaceName = reader["RaceName"].ToString();
                                viewSuperHero.Publisher_name = reader["Publisher_name"].ToString();
                                viewSuperHero.AlignmentName = reader["AlignmentName"].ToString();
                                viewSuperHero.EyeColourName = reader["EyeColourName"].ToString();
                                viewSuperHero.HairColourName = reader["HairColourName"].ToString();
                                viewSuperHero.SkinColourName = reader["SkinColourName"].ToString();

                                viewSuperHeroLists.Add(viewSuperHero);
                            }
                        }
                    }
                }
                catch (Exception exception)
                {
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewSuperHeroLists;

        }

        public IEnumerable<SuperHeroApprove> GetViewSuperHeroApprovesById(int superHeroId)
        {

            List<SuperHeroApprove> superheroApproveLists = new List<SuperHeroApprove>();

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (superHeroId != 0)
                    {

                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add(name: "@SuperHeroId", superHeroId);


                        using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetViewSuperHeroApprovesById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
                        {

                            while (reader.Read())
                            {
                                SuperHeroApprove superheroApprove = new SuperHeroApprove();
                                if (reader["SuperHeroApproveID"] != DBNull.Value)
                                    superheroApprove.SuperHeroApproveID = int.Parse(reader["SuperHeroApproveID"].ToString());
                                if (reader["SuperHeroId"] != DBNull.Value)
                                    superheroApprove.SuperHeroId = int.Parse(reader["SuperHeroId"].ToString());

                                if (reader["UserInfoID"] != DBNull.Value)
                                    superheroApprove.UserInfoID = int.Parse(reader["UserInfoID"].ToString());

                                superheroApprove.UserInfoJobTitle = reader["UserInfoJobTitle"].ToString();

                                superheroApprove.CreateFullName = reader["CreateFullName"].ToString();

                                if (reader["CreateDate"] != DBNull.Value)
                                    superheroApprove.CreateDate = DateTime.Parse(reader["CreateDate"].ToString());

                                superheroApproveLists.Add(superheroApprove);
                            }
                        }

                    }
                }
                catch (Exception exception)
                {
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return superheroApproveLists;

        }

        public IEnumerable<SuperHeroLog> GetViewSuperHeroLogsById(int superHeroId)
        {

            List<SuperHeroLog> superheroLogLists = new List<SuperHeroLog>();
            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (superHeroId != 0)
                    {

                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add(name: "@SuperHeroId", superHeroId);


                        using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetViewSuperHeroLogsById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
                        {

                            while (reader.Read())
                            {
                                SuperHeroLog superheroLog = new SuperHeroLog();
                                if (reader["SuperHeroLogID"] != DBNull.Value)
                                    superheroLog.SuperHeroLogID = int.Parse(reader["SuperHeroLogID"].ToString());
                                if (reader["SuperHeroId"] != DBNull.Value)
                                    superheroLog.SuperHeroId = int.Parse(reader["SuperHeroId"].ToString());
                                superheroLog.LogMessage = reader["LogMessage"].ToString();
                                superheroLog.CreateFullName = reader["CreateFullName"].ToString();
                                if (reader["CreateDate"] != DBNull.Value)
                                    superheroLog.CreateDate = DateTime.Parse(reader["CreateDate"].ToString());

                                superheroLogLists.Add(superheroLog);
                            }
                        }
                    }
                }
                catch (Exception exception)
                {
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return superheroLogLists;

        }

        public IEnumerable<UserInfoUserInfoCompanyXref> GetLoadUserInfoUserInfoCompanyXrefsById(int userInfoID)
        {
            IEnumerable<UserInfoUserInfoCompanyXref> userInfoUserInfoCompanyXrefLists = new List<UserInfoUserInfoCompanyXref>();

            if (userInfoID != 0)
            {
                LoadUserInfoStringRepository loadUserInfoStringRepository = new LoadUserInfoStringRepository();
                userInfoUserInfoCompanyXrefLists = loadUserInfoStringRepository.GetLoadUserInfoUserInfoCompanyXrefsById(userInfoID);
            }

            return userInfoUserInfoCompanyXrefLists;

        }


        public ViewSuperHero GetViewSuperHeroById(int superHeroId)
        {

            ViewSuperHero viewSuperHero = new ViewSuperHero();

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (superHeroId != 0)
                    {

                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add(name: "@SuperHeroId", superHeroId);


                        using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetViewSuperHeroById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
                        {
                            if (reader.Read())
                            {
                                if (reader["SuperHeroId"] != DBNull.Value)
                                    viewSuperHero.SuperHeroId = int.Parse(reader["SuperHeroId"].ToString());
                                if (reader["SuperHeroUserInfoStatusID"] != DBNull.Value)
                                    viewSuperHero.SuperHeroUserInfoStatusID = int.Parse(reader["SuperHeroUserInfoStatusID"].ToString());
                                if (reader["SuperHeroUserInfoCompanyID"] != DBNull.Value)
                                    viewSuperHero.SuperHeroUserInfoCompanyID = int.Parse(reader["SuperHeroUserInfoCompanyID"].ToString());
                                viewSuperHero.SuperHero_name = reader["SuperHero_name"].ToString();
                                viewSuperHero.Full_name = reader["Full_name"].ToString();
                                if (reader["Gender_id"] != DBNull.Value)
                                    viewSuperHero.Gender_id = int.Parse(reader["Gender_id"].ToString());
                                if (reader["Eye_colour_id"] != DBNull.Value)
                                    viewSuperHero.Eye_colour_id = int.Parse(reader["Eye_colour_id"].ToString());
                                if (reader["Hair_colour_id"] != DBNull.Value)
                                    viewSuperHero.Hair_colour_id = int.Parse(reader["Hair_colour_id"].ToString());
                                if (reader["Skin_colour_id"] != DBNull.Value)
                                    viewSuperHero.Skin_colour_id = int.Parse(reader["Skin_colour_id"].ToString());
                                if (reader["Race_id"] != DBNull.Value)
                                    viewSuperHero.Race_id = int.Parse(reader["Race_id"].ToString());
                                if (reader["Publisher_id"] != DBNull.Value)
                                    viewSuperHero.Publisher_id = int.Parse(reader["Publisher_id"].ToString());
                                if (reader["Alignment_id"] != DBNull.Value)
                                    viewSuperHero.Alignment_id = int.Parse(reader["Alignment_id"].ToString());
                                if (reader["Height_cm"] != DBNull.Value)
                                    viewSuperHero.Height_cm = int.Parse(reader["Height_cm"].ToString());
                                if (reader["Weight_kg"] != DBNull.Value)
                                    viewSuperHero.Weight_kg = int.Parse(reader["Weight_kg"].ToString());
                                if (reader["SuperHeroActiveYesNo"] != DBNull.Value)
                                    viewSuperHero.SuperHeroActiveYesNo = bool.Parse(reader["SuperHeroActiveYesNo"].ToString());
                                viewSuperHero.UserInfoCompanyName = reader["UserInfoCompanyName"].ToString();
                                viewSuperHero.UserInfoStatusName = reader["UserInfoStatusName"].ToString();
                                viewSuperHero.GenderName = reader["GenderName"].ToString();
                                viewSuperHero.RaceName = reader["RaceName"].ToString();
                                viewSuperHero.Publisher_name = reader["Publisher_name"].ToString();
                                viewSuperHero.AlignmentName = reader["AlignmentName"].ToString();
                                viewSuperHero.EyeColourName = reader["EyeColourName"].ToString();
                                viewSuperHero.HairColourName = reader["HairColourName"].ToString();
                                viewSuperHero.SkinColourName = reader["SkinColourName"].ToString();

                            }
                        }

                    }
                    else
                    {
                        viewSuperHero.ErrID = 1;
                        viewSuperHero.ErrText = "superHeroId cannot be zero.";
                    }

                }
                catch (Exception exception)
                {
                    Errors(viewSuperHero);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewSuperHero;

        }

        public ViewSuperHero InsertViewSuperHero(ViewSuperHero viewSuperHero)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (viewSuperHero != null)
                    {
                        if (viewSuperHero.SuperHeroId != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@SuperHeroId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@SuperHeroUserInfoStatusID", viewSuperHero.SuperHeroUserInfoStatusID);
                            parameters.Add(name: "@SuperHeroUserInfoCompanyID", viewSuperHero.SuperHeroUserInfoCompanyID);
                            parameters.Add(name: "@SuperHero_name", viewSuperHero.SuperHero_name);
                            parameters.Add(name: "@Full_name", viewSuperHero.Full_name);
                            parameters.Add(name: "@Gender_id", viewSuperHero.Gender_id);
                            parameters.Add(name: "@Eye_colour_id", viewSuperHero.Eye_colour_id);
                            parameters.Add(name: "@Hair_colour_id", viewSuperHero.Hair_colour_id);
                            parameters.Add(name: "@Skin_colour_id", viewSuperHero.Skin_colour_id);
                            parameters.Add(name: "@Race_id", viewSuperHero.Race_id);
                            parameters.Add(name: "@Publisher_id", viewSuperHero.Publisher_id);
                            parameters.Add(name: "@Alignment_id", viewSuperHero.Alignment_id);
                            parameters.Add(name: "@Height_cm", viewSuperHero.Height_cm);
                            parameters.Add(name: "@Weight_kg", viewSuperHero.Weight_kg);
                            parameters.Add(name: "@SuperHeroActiveYesNo", viewSuperHero.SuperHeroActiveYesNo);

                            parameters.Add(name: "@UpdateUserName", viewSuperHero.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", viewSuperHero.UpdateFullName);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminInsertViewSuperHeroById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                viewSuperHero.ErrID = errID;
                                viewSuperHero.ErrText = errText;

                            }
                            else
                            {
                                int superHeroId = parameters.Get<int>("@SuperHeroId");
                                viewSuperHero.SuperHeroId = superHeroId;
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
                    Errors(viewSuperHero);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewSuperHero;
        }

        public ViewSuperHero UpdateViewSuperHero(ViewSuperHero viewSuperHero)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (viewSuperHero != null)
                    {

                        if (viewSuperHero.SuperHeroId != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@SuperHeroId", viewSuperHero.SuperHeroId);
                            parameters.Add(name: "@SuperHeroUserInfoStatusID", viewSuperHero.SuperHeroUserInfoStatusID);
                            parameters.Add(name: "@SuperHeroUserInfoCompanyID", viewSuperHero.SuperHeroUserInfoCompanyID);
                            parameters.Add(name: "@SuperHero_name", viewSuperHero.SuperHero_name);
                            parameters.Add(name: "@Full_name", viewSuperHero.Full_name);
                            parameters.Add(name: "@Gender_id", viewSuperHero.Gender_id);
                            parameters.Add(name: "@Eye_colour_id", viewSuperHero.Eye_colour_id);
                            parameters.Add(name: "@Hair_colour_id", viewSuperHero.Hair_colour_id);
                            parameters.Add(name: "@Skin_colour_id", viewSuperHero.Skin_colour_id);
                            parameters.Add(name: "@Race_id", viewSuperHero.Race_id);
                            parameters.Add(name: "@Publisher_id", viewSuperHero.Publisher_id);
                            parameters.Add(name: "@Alignment_id", viewSuperHero.Alignment_id);
                            parameters.Add(name: "@Height_cm", viewSuperHero.Height_cm);
                            parameters.Add(name: "@Weight_kg", viewSuperHero.Weight_kg);
                            parameters.Add(name: "@SuperHeroActiveYesNo", viewSuperHero.SuperHeroActiveYesNo);

                            parameters.Add(name: "@UpdateUserName", viewSuperHero.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", viewSuperHero.UpdateFullName);
                            parameters.Add(name: "@NoteMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminUpdateViewSuperHeroById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                viewSuperHero.ErrID = errID;
                                viewSuperHero.ErrText = errText;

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
                    Errors(viewSuperHero);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewSuperHero;
        }

        public ViewSuperHero SignedUnsignedUpdateViewSuperHero(ViewSuperHero viewSuperHero)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (viewSuperHero != null)
                    {

                        if (viewSuperHero.SuperHeroId != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@SuperHeroId", viewSuperHero.SuperHeroId);
                            parameters.Add(name: "@SuperHeroUserInfoStatusID", viewSuperHero.SuperHeroUserInfoStatusID);
                            parameters.Add(name: "@SuperHeroUserInfoCompanyID", viewSuperHero.SuperHeroUserInfoCompanyID);
                            parameters.Add(name: "@SuperHero_name", viewSuperHero.SuperHero_name);
                            parameters.Add(name: "@Full_name", viewSuperHero.Full_name);
                            parameters.Add(name: "@Gender_id", viewSuperHero.Gender_id);
                            parameters.Add(name: "@Eye_colour_id", viewSuperHero.Eye_colour_id);
                            parameters.Add(name: "@Hair_colour_id", viewSuperHero.Hair_colour_id);
                            parameters.Add(name: "@Skin_colour_id", viewSuperHero.Skin_colour_id);
                            parameters.Add(name: "@Race_id", viewSuperHero.Race_id);
                            parameters.Add(name: "@Publisher_id", viewSuperHero.Publisher_id);
                            parameters.Add(name: "@Alignment_id", viewSuperHero.Alignment_id);
                            parameters.Add(name: "@Height_cm", viewSuperHero.Height_cm);
                            parameters.Add(name: "@Weight_kg", viewSuperHero.Weight_kg);
                            parameters.Add(name: "@SuperHeroActiveYesNo", viewSuperHero.SuperHeroActiveYesNo);

                            parameters.Add(name: "@UpdateUserName", viewSuperHero.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", viewSuperHero.UpdateFullName);
                            parameters.Add(name: "@NoteMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminUpdateViewSuperHeroById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                viewSuperHero.ErrID = errID;
                                viewSuperHero.ErrText = errText;

                            }
                            else
                            {
                                string memoMessage = parameters.Get<string>(name: "@NoteMessage");
                                viewSuperHero.NoteMessage = memoMessage;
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
                    Errors(viewSuperHero);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewSuperHero;
        }

        public ViewSuperHero ApproveCompeteRejectRevokeViewSuperHero(ViewSuperHero viewSuperHero, string noteMessage)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (viewSuperHero != null)
                    {

                        if (viewSuperHero.SuperHeroId != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@SuperHeroId", viewSuperHero.SuperHeroId);

                            parameters.Add(name: "@UserInfoID", viewSuperHero._UserInfoID);
                            parameters.Add(name: "@UserInfoJobTitle", viewSuperHero._UserInfoJobTitle);
                            parameters.Add(name: "@SuperHeroUserInfoStatusID", viewSuperHero.SuperHeroUserInfoStatusID);
                            parameters.Add(name: "@Message", noteMessage);
                            parameters.Add(name: "@UpdateUserName", viewSuperHero.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", viewSuperHero.UpdateFullName);
                            parameters.Add(name: "@NoteMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminApproveCompeteRejectRevokeViewSuperHeroById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                viewSuperHero.ErrID = errID;
                                viewSuperHero.ErrText = errText;

                            }
                            else
                            {
                                string memoMessage = parameters.Get<string>(name: "@NoteMessage");
                                viewSuperHero.NoteMessage = memoMessage;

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
                    Errors(viewSuperHero);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewSuperHero;
        }


        public ViewSuperHero DeleteViewSuperHero(int superHeroId, ViewSuperHero viewSuperHero)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (viewSuperHero != null)
                    {

                        if (superHeroId != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@SuperHeroId", superHeroId);

                            parameters.Add(name: "@UpdateUserName", viewSuperHero.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", viewSuperHero.UpdateFullName);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminDeleteViewSuperHeroById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                viewSuperHero.ErrID = errID;
                                viewSuperHero.ErrText = errText;
                            }
                            else
                            {
                                viewSuperHero.DeleteTrueFalse = true;
                            }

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
                    Errors(viewSuperHero);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewSuperHero;
        }

        private void Errors(ViewSuperHero viewSuperHero)
        {
            viewSuperHero.ErrID = 1;
            viewSuperHero.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
        }
        #endregion

    }


}
