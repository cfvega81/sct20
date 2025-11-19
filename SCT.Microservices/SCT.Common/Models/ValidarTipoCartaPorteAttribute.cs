using System;
using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models
{
    public class ValidarTipoCartaPorteAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is GenerarCartaPorteModel dto)
            {
                if (dto.ClienteId < 1)
                {
                    return new ValidationResult(
                        "No se ha especificado el cliente.",
                        new[] { nameof(dto.ClienteId) }
                        );
                }

                if (dto.TipoGeneracion == TipoGeneracionCartaPorte.ConViaje)
                {
                    if (dto.Viajes?.Length == 0)
                    {
                        return new ValidationResult(
                            "No se han especificado los viajes a facturar.",
                            new[] { nameof(dto.Viajes) }
                            );
                    }

                    foreach (var item in dto.Viajes)
                    {
                        if (item.ViajeId < 1)
                        {
                            return new ValidationResult(
                                "No se ha especificado el viaje a facturar.",
                                new[] { nameof(item.ViajeId) }
                                );
                        }
                    }
                }
                else if (dto.TipoGeneracion == TipoGeneracionCartaPorte.SinViaje)
                {
                    if (dto.Viajes?.Length == 0)
                    {
                        return new ValidationResult(
                            "No se han especificado los datos a facturar.",
                            new[] { nameof(dto.Viajes) }
                            );
                    }

                    foreach (var item in dto.Viajes)
                    {
                        if (item.SocioId < 1)
                        {
                            return new ValidationResult(
                                "No se ha especificado a el socio de esta factura.",
                                new[] { nameof(item.SocioId) }
                                );
                        }
                        if (item.CamionId < 1)
                        {
                            return new ValidationResult(
                                "No se ha especificado a el camión de esta factura.",
                                new[] { nameof(item.CamionId) }
                                );
                        }
                    }

                    if (dto.PrecioPorUnidad < 0.0001m)
                    {
                        return new ValidationResult(
                            "No se ha especificado el precio por unidad del viaje de esta factura.",
                            new[] { nameof(dto.PrecioPorUnidad) }
                            );
                    }
                }
            }

            return ValidationResult.Success;
        }
    }
}
