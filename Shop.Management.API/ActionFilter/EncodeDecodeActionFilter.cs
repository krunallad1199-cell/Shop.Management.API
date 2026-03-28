using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Text.Json.Nodes;

namespace SyncWare.Config.API.Filters
{
    public class EncodeDecodeActionFilter : ActionFilterAttribute
    {
        private readonly IConfiguration _configuration;

        public EncodeDecodeActionFilter(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            string? ApplicationMode = _configuration["ApplicationMode"];

            if (ApplicationMode == "development")
                return;

            object? resultObject = null;
            if (context.Result is ObjectResult objectResult)
            {
                resultObject = objectResult.Value;
            }
            if (resultObject != null)
            {
                string json = JsonConvert.SerializeObject(resultObject, new JsonSerializerSettings
                {
                    ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
                });
                var byteValue = Encoding.UTF8.GetBytes(json);
                string enStatus = Convert.ToBase64String(byteValue);

                //Changing the default return value of the action method to new result
                var newResult = new JsonResult(enStatus);
                context.Result = newResult;
            }
            base.OnActionExecuted(context);
        }
        public override async void OnActionExecuting(ActionExecutingContext context)
        {
            string? ApplicationMode = _configuration["ApplicationMode"];

            if (ApplicationMode == "development")
                return;

            var req = context.HttpContext.Request;

            //Taking the reading point(cursor) to the begin because it is already read once 
            req.Body.Seek(0, SeekOrigin.Begin);

            string requestString = string.Empty;
            Stream bodyStream = req.Body;
            using (var reader = new StreamReader(bodyStream))
            {
                requestString = await reader.ReadToEndAsync();
            }

            if (requestString != null && requestString != string.Empty)
            {
                JObject? jsonObject = JsonConvert.DeserializeObject(requestString) as JObject;
                string? base64string = string.Empty;
                JArray? jsonBase64Array = null;

                if (jsonObject == null)
                {
                    jsonBase64Array = JsonConvert.DeserializeObject(requestString) as JArray;

                    var data = jsonBase64Array?.Select(x => x).FirstOrDefault();

                    base64string = data?["data"]?.ToString();
                }
                else
                    base64string = jsonObject["data"]?.ToString();

                if (base64string != null)
                {
                    //Getting the Type of the parameter from the action method attached to this filter
                    var paramDescriptor = context.ActionDescriptor.Parameters
                        .Where(x => x.BindingInfo?.BindingSource?.DisplayName == "Body")
                        .FirstOrDefault();

                    Type? currentActionParamType = paramDescriptor?.ParameterType;

                    if (currentActionParamType != null)
                    {
                        try
                        {
                            var byteValue = Convert.FromBase64String(base64string);
                            var deStatus = Encoding.UTF8.GetString(byteValue);

                            var jObject = JsonConvert.DeserializeObject(deStatus, currentActionParamType);
                            string? parameter = context.ActionDescriptor.Parameters
                                .Where(x => x.BindingInfo?.BindingSource?.DisplayName == "Body")
                                .FirstOrDefault()?.Name;
                            if (parameter != null)
                            {
                                context.ActionArguments[parameter] = jObject;
                            }
                        }
                        catch (Exception)
                        {

                        }
                    }

                }
                else
                {
                    var firstParam = context.ActionDescriptor.Parameters.FirstOrDefault();
                    if (firstParam != null)
                    {
                        var parameterObject = Activator.CreateInstance(firstParam.ParameterType);
                        context.ActionArguments[firstParam.Name] = parameterObject;
                    }
                }
            }
            base.OnActionExecuting(context);
        }
    }
}
