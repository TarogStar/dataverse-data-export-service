using Microsoft.Extensions.Logging;
using Microsoft.PowerPlatform.Dataverse.Client;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Metadata;
using Microsoft.Xrm.Sdk.Metadata.Query;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EmBrito.Dataverse.DataExport.Core
{
    public class DataverseMetadataService
    {

        ServiceClient client;

        public DataverseMetadataService(ServiceClient serviceClient)
        {
            client = serviceClient ?? throw new ArgumentNullException(nameof(serviceClient));
        }

        public async Task<EntityMetadata?> GetMetadata(string logicalName)
        {
            var query = new EntityQueryExpression
            {
                Properties = new MetadataPropertiesExpression(
                    "Attributes",
                    "ChangeTrackingEnabled",
                    "LogicalName", 
                    "PrimaryIdAttribute", 
                    "PrimaryNameAttribute", 
                    "SchemaName"),
                Criteria = new MetadataFilterExpression(LogicalOperator.And)
                {
                    Conditions =
                    {
                        new MetadataConditionExpression("LogicalName", MetadataConditionOperator.Equals, logicalName)
                    }
                }
            };

            var req = new RetrieveMetadataChangesRequest
            {
                Query = query
            };

            var resp = await client.ExecuteAsync(req);
            var metadata = ((RetrieveMetadataChangesResponse)resp).EntityMetadata.FirstOrDefault();

            return metadata;
        }

        /// <summary>
        /// Retrieves the list of attribute logical names defined in a saved (system) view's FetchXML.
        /// Returns null if the view uses all-attributes or contains no explicit attribute elements.
        /// </summary>
        public async Task<HashSet<string>?> GetViewColumns(Guid viewId)
        {
            var entity = await client.RetrieveAsync("savedquery", viewId, new ColumnSet("fetchxml"));
            var fetchXml = entity.GetAttributeValue<string>("fetchxml");

            if (string.IsNullOrWhiteSpace(fetchXml))
            {
                return null;
            }

            var doc = XDocument.Parse(fetchXml);
            var entityElement = doc.Descendants("entity").FirstOrDefault();

            if (entityElement == null)
            {
                return null;
            }

            // If the view uses <all-attributes/>, treat as no filtering
            if (entityElement.Descendants("all-attributes").Any())
            {
                return null;
            }

            var columns = entityElement
                .Elements("attribute")
                .Select(a => a.Attribute("name")?.Value)
                .Where(n => !string.IsNullOrEmpty(n))
                .Select(n => n!)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            return columns.Count > 0 ? columns : null;
        }

        public async Task EnableChangeTracking(EntityMetadata entityMetadata)
        {
            entityMetadata.ChangeTrackingEnabled = true;

            var req = new UpdateEntityRequest
            {
                Entity = entityMetadata,
            };

            var resp = await client.ExecuteAsync(req);
        }
    }
}
