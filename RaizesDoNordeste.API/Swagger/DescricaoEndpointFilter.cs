using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace RaizesDoNordeste.API.Swagger;

// passa o [EndpointSummary] e o [EndpointDescription] dos controllers para o Swagger
public class DescricaoEndpointFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;

        var resumo = metadata.OfType<IEndpointSummaryMetadata>().LastOrDefault();
        if (resumo is not null)
            operation.Summary = resumo.Summary;

        var descricao = metadata.OfType<IEndpointDescriptionMetadata>().LastOrDefault();
        if (descricao is not null)
            operation.Description = descricao.Description;
    }
}
