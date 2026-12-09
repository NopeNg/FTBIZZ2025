using axRazor.Shared;
using Main.Utilities;
using Share.Utilities;
using static axRazor.Shared.AxReflectionHelper;

namespace FTSvnWeb.Server.Extensions
{
    public static class AxModelMetadataExtensions
    {
        /// <summary>
        /// Chuyển đổi từ AxModelMetadata sang MetadataModel
        /// </summary>
        public static MetadataModel ToMetadataModel<T>(this AxModelMetadata ax) where T : class
        {
            if (ax == null) return new MetadataModel();

            return new MetadataModel
            {
                ModelName = ax.ModelName,
                Properties = ax.Properties.Select(p => new PropertyExtra
                {
                    Name = p.Name,
                    PropertyType = p.PropertyType,
                    FullTypeName = p.FullTypeName,
                    IsReadOnly = p.IsReadOnly
                }).ToList()
            };
        }
    }
}
