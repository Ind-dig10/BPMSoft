define("AccountSectionV2", [], function() {
	return {
		entitySchemaName: "Account",
		details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,
		diff: /**SCHEMA_DIFF*/[
			{ // добавление самой кнопки
				"operation": "insert",
				"name": "DataGridActiveRowCallDriverAction",
				"parentName": "DataGrid",
				"propertyName": "activeRowActions",
"values": {
						"itemType": BPMSoft.ViewItemType.BUTTON,
						"caption": {"bindTo": "Resources.Strings.OpenButtonCaption"},
						"classes": {
							"textClass": ["actions-button-margin-right"]
						},
						"visible": {
							"bindTo": "isSchedulerDataView"
						},
						"enabled": {"bindTo": "getSchedulerButtonsEnabled"},
						"click": {"bindTo": "openItem"}
					}
			}
		]/**SCHEMA_DIFF*/,
		methods: {}
	};
});
