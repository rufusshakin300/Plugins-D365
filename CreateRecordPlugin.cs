using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Linq;

namespace Addressscreation
{
    public class CreateRecordPlugin : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            IPluginExecutionContext context =
                (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));

            IOrganizationServiceFactory factory =
                (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));

            IOrganizationService service =
                factory.CreateOrganizationService(context.UserId);

            // =========================================
            // QUALIFY LEAD
            // =========================================
            if (context.MessageName == "QualifyLead")
            {
                EntityReferenceCollection createdEntities =
                    (EntityReferenceCollection)context.OutputParameters["CreatedEntities"];

                EntityReference accountRef =
                    createdEntities.FirstOrDefault(x => x.LogicalName == "account");

                if (accountRef == null)
                {
                    return;
                }

                EntityReference leadRef =
                    (EntityReference)context.InputParameters["LeadId"];

                Guid leadId = leadRef.Id;

                Entity lead = service.Retrieve(
                    "lead",
                    leadId,
                    new ColumnSet(
                        "firstname",
                        "lastname",
                        "address1_line1",
                        "address1_line2",
                        "address1_line3",
                        "address1_city",
                        "address1_stateorprovince",
                        "address1_country",
                        "address1_postalcode",
                        "telephone1"
                    ));

                Entity address = new Entity("bsoft_address");

                address["bsoft_account"] =
                    new EntityReference("account", accountRef.Id);

                address["bsoft_name"] =
                    $"{lead.GetAttributeValue<string>("firstname")} {lead.GetAttributeValue<string>("lastname")}";

                address["bsoft_street1"] =
                    lead.GetAttributeValue<string>("address1_line1");

                address["bsoft_street2"] =
                    lead.GetAttributeValue<string>("address1_line2");

                address["bsoft_street3"] =
                    lead.GetAttributeValue<string>("address1_line3");

                address["bsoft_city"] =
                    lead.GetAttributeValue<string>("address1_city");

                address["bsoft_stateprovince"] =
                    lead.GetAttributeValue<string>("address1_stateorprovince");

                address["bsoft_countryregion"] =
                    lead.GetAttributeValue<string>("address1_country");

                address["bsoft_zippostalcode"] =
                    lead.GetAttributeValue<string>("address1_postalcode");

                address["bsoft_phone"] =
                    lead.GetAttributeValue<string>("telephone1");

                service.Create(address);
            }

            // =========================================
            // ACCOUNT UPDATE
            // =========================================
            if (context.MessageName == "Update"
                && context.InputParameters.Contains("Target")
                && context.InputParameters["Target"] is Entity target
                && target.LogicalName == "account")
            {
                Entity account = service.Retrieve(
                    "account",
                    target.Id,
                    new ColumnSet(
                        "name",
                        "address1_line1",
                        "address1_line2",
                        "address1_line3",
                        "address1_city",
                        "address1_stateorprovince",
                        "address1_country",
                        "address1_postalcode",
                        "telephone1"));

                QueryExpression query =
                    new QueryExpression("bsoft_address");

                query.ColumnSet = new ColumnSet(true);

                query.Criteria.AddCondition(
                    "bsoft_account",
                    ConditionOperator.Equal,
                    account.Id);

                EntityCollection addresses =
                    service.RetrieveMultiple(query);

                if (addresses.Entities.Count > 0)
                {
                    Entity address = addresses.Entities[0];

                    address["bsoft_name"] =
                        account.GetAttributeValue<string>("name");

                    address["bsoft_street1"] =
                        account.GetAttributeValue<string>("address1_line1");

                    address["bsoft_street2"] =
                        account.GetAttributeValue<string>("address1_line2");

                    address["bsoft_street3"] =
                        account.GetAttributeValue<string>("address1_line3");

                    address["bsoft_city"] =
                        account.GetAttributeValue<string>("address1_city");

                    address["bsoft_stateprovince"] =
                        account.GetAttributeValue<string>("address1_stateorprovince");

                    address["bsoft_countryregion"] =
                        account.GetAttributeValue<string>("address1_country");

                    address["bsoft_zippostalcode"] =
                        account.GetAttributeValue<string>("address1_postalcode");

                    address["bsoft_phone"] =
                        account.GetAttributeValue<string>("telephone1");

                    service.Update(address);
                }
            }
        }
    }
}