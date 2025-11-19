using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace SCT.PrinterService
{
    public class JsonEntityBinder : IModelBinder
    {
        public JsonEntityBinder()
        {

        }

        public async Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
            {
                throw new ArgumentNullException(nameof(bindingContext));
            }

            var modelName = bindingContext.FieldName;

            if (bindingContext.ModelType == typeof(CancellationToken))
            {
                return;
            }

            var obj = await bindingContext.HttpContext.Request.ReadFromJsonAsync(bindingContext.ModelType);

            bindingContext.Result = ModelBindingResult.Success(obj);
        }
    }
}
