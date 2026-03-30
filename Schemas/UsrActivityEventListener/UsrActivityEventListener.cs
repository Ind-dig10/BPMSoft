 namespace BPMSoft.Configuration
{
	using System.Linq;
	using System;
	using BPMSoft.Common;
	using BPMSoft.Configuration.RightsService;
	using BPMSoft.Core;
	using BPMSoft.Core.DB;
	using BPMSoft.Core.Entities;
	using BPMSoft.Core.Entities.Events;
	using SystemSettings = BPMSoft.Core.Configuration.SysSettings;

	/// <summary>
	/// Activity event listener
	/// </summary>
	[EntityEventListener(SchemaName = "Activity")]
	public class CaseRightsEventListener : BaseEntityEventListener
	{
		private UserConnection _uc;

		public override void OnUpdated(object sender, EntityAfterEventArgs e) 
        {
            base.OnUpdated(sender, e);
            Entity activity = (Entity)sender;
            _uc = activity.UserConnection;

            if (e.ModifiedColumnValues.Any(x => x.Name == nameof(Activity.Status)))
            {
                var entity = (Entity)sender;
                InsertSocialChannel(entity);
            }
        }

        /// <summary>
        /// Вставка записи в ленту
        /// </summary>
        /// <param name="moddifiedId"></param>
        /// <param name="statusId"></param>
		private void InsertSocialChannel(Guid moddifiedId, Guid statusId)
		{
            try
            {
                Entity SocialChannelEntity = _uc.EntitySchemaManager.GetInstanceByName(nameof(SocialMessage)).CreateEntity(_uc);
                SocialChannelEntity.SetDefColumnValues();
                SocialChannelEntity.SetColumnValue("Name", "Иван Иванов");
                SocialChannelEntity.SetColumnValue("JobTitle", "Менеджер");

                if (SocialChannelEntity.Save())
                {
                    Guid newRecordId = SocialChannelEntity.PrimaryColumnValue;
                }
                else
                {
                }
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }

}

