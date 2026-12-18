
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


    public partial class AdminAttributeRepository : IAttributeRepository
    {

        #region AdminAttributeRepository

        public IEnumerable<Models.Attribute> GetAttributes()
        {
            List<Models.Attribute> attributeLists = new List<Models.Attribute>();

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {
                    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetAttributes]"))
                    {

                        while (reader.Read())
                        {
                            Models.Attribute attribute = new Models.Attribute();
                            if (reader["AttributeId"] != DBNull.Value)
                                attribute.AttributeId = int.Parse(reader["AttributeId"].ToString());
                            attribute.AttributeName = reader["AttributeName"].ToString();
                            if (reader["AttributeActiveYesNo"] != DBNull.Value)
                                attribute.AttributeActiveYesNo = bool.Parse(reader["AttributeActiveYesNo"].ToString());

                            attributeLists.Add(attribute);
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

            return attributeLists;

        }

        public Models.Attribute GetAttributeById(int attributeId)
        {

            Models.Attribute attribute = new Models.Attribute();

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (attributeId != 0)
                    {

                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add(name: "@AttributeId", attributeId);


                        using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetAttributeById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
                        {
                            if (reader.Read())
                            {
                                if (reader["AttributeId"] != DBNull.Value)
                                    attribute.AttributeId = int.Parse(reader["AttributeId"].ToString());
                                attribute.AttributeName = reader["AttributeName"].ToString();
                                if (reader["AttributeActiveYesNo"] != DBNull.Value)
                                    attribute.AttributeActiveYesNo = bool.Parse(reader["AttributeActiveYesNo"].ToString());

                            }
                        }
                    }
                    else
                    {
                        attribute.ErrID = 1;
                        attribute.ErrText = "attributeId cannot be zero.";
                    }

                }
                catch (Exception exception)
                {
                    Errors(attribute);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return attribute;

        }

        public Models.Attribute InsertAttribute(Models.Attribute attribute)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (attribute != null)
                    {
                        if (attribute.AttributeId != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@AttributeId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@AttributeName", attribute.AttributeName);
                            parameters.Add(name: "@AttributeActiveYesNo", attribute.AttributeActiveYesNo);

                            parameters.Add(name: "@UpdateUserName", attribute.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", attribute.UpdateFullName);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminInsertAttributeById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                attribute.ErrID = errID;
                                attribute.ErrText = errText;

                            }
                            else
                            {
                                int attributeId = parameters.Get<int>("@AttributeId");
                                attribute.AttributeId = attributeId;
                            }

                        }
                        else
                        {
                            attribute.ErrID = 1;
                            attribute.ErrText = "AttributeId cannot be zero.";
                        }

                    }
                    else
                    {
                        attribute = new Models.Attribute()
                        {
                            ErrID = 1,
                            ErrText = "Attribute cannot be null."
                        };
                    }

                }
                catch (Exception exception)
                {
                    Errors(attribute);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }
            return attribute;
        }

        public Models.Attribute UpdateAttribute(Models.Attribute attribute)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (attribute != null)
                    {

                        if (attribute.AttributeId != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@AttributeId", attribute.AttributeId);
                            parameters.Add(name: "@AttributeName", attribute.AttributeName);
                            parameters.Add(name: "@AttributeActiveYesNo", attribute.AttributeActiveYesNo);

                            parameters.Add(name: "@UpdateUserName", attribute.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", attribute.UpdateFullName);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminUpdateAttributeById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                attribute.ErrID = errID;
                                attribute.ErrText = errText;

                            }

                        }
                        else
                        {
                            attribute.ErrID = 1;
                            attribute.ErrText = "AttributeId cannot be zero.";
                        }

                    }
                    else
                    {
                        attribute = new Models.Attribute()
                        {
                            ErrID = 1,
                            ErrText = "Attribute cannot be null."
                        };
                    }

                }
                catch (Exception exception)
                {
                    Errors(attribute);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return attribute;
        }

        public Models.Attribute DeleteAttribute(int attributeId, Models.Attribute attribute)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (attribute != null)
                    {

                        if (attributeId != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@AttributeId", attributeId);

                            parameters.Add(name: "@UpdateUserName", attribute.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", attribute.UpdateFullName);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminDeleteAttributeById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                attribute.ErrID = errID;
                                attribute.ErrText = errText;
                            }
                            else
                            {
                                attribute.DeleteTrueFalse = true;
                            }

                        }
                        else
                        {
                            attribute.ErrID = 1;
                            attribute.ErrText = "attributeId cannot be zero.";
                        }
                    }
                    else
                    {
                        attribute = new Models.Attribute()
                        {
                            ErrID = 1,
                            ErrText = "Attribute cannot be null."
                        };
                    }

                }
                catch (Exception exception)
                {
                    Errors(attribute);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return attribute;
        }

        private void Errors(Models.Attribute attribute)
        {
            attribute.ErrID = 1;
            attribute.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
        }
        #endregion

    }


}
