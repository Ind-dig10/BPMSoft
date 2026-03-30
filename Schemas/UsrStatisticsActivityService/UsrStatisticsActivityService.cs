namespace BPMSoft.Configuration.UsrGroupSectionService
{
    using System;
    using System.ServiceModel;
    using System.ServiceModel.Web;
    using System.ServiceModel.Activation;
    using BPMSoft.Core;
    using BPMSoft.Core.DB;
    using BPMSoft.Common;
    using BPMSoft.Web.Common;
    using BPMSoft.Core.Entities; 

    [ServiceContract]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class UsrStatisticsActivityService: BaseService
    {

        [OperationContract]
        [WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        ResponseFormat = WebMessageFormat.Json)]
        public int GetStatisticsActivityService(Guid contactId) 
        {
            var countQuery = new Select(UserConnection)
                .Column(Func.Count("Id")).As("Count")
                .From(nameof(Activity))
                .Where(nameof(Activity.CreatedById)).IsEqual(Column.Parameter(contactId))
                as Select;
            int result = countQuery.ExecuteScalar<int>();
            
            return result;
        }
    }
}