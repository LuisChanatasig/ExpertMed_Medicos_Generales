namespace ExpertMed.Models
{
    public class ConsentimientoInformadoPdfDto
    {
        // C — Consentimiento principal
        public string? Fecha { get; set; }
        public string? Hora { get; set; }
        public string? NombrePaciente { get; set; }
        public string? CedulaPaciente { get; set; }
        public string? NombreProfesional { get; set; }
        public string? CodigoProfesional { get; set; }
        public string? Procedimiento { get; set; }
        public string? Informacion { get; set; }

        // Representante legal
        public string? Representante { get; set; }
        public string? CedulaRepresentante { get; set; }
        public string? Parentesco { get; set; }

        // Flags — el usuario activa estas secciones desde el modal
        public bool IncluirNegativa { get; set; }
        public bool IncluirRevocatoria { get; set; }

        // D — Negativa
        public string? FechaNegativa { get; set; }
        public string? Testigo { get; set; }
        public string? CedulaTestigo { get; set; }

        // D — Negativa (campos mapeados a plantilla)
        public string? NombrePacienteNegativa { get; set; }
        public string? CedulaPacienteNegativa { get; set; }
        public string? NombreProfesionalNegativa { get; set; }
        public string? RepresentanteNegativa { get; set; }
        public string? CedulaRepresentanteNegativa { get; set; }
        public string? ParentescoNegativa { get; set; }
        public string? NombreTestigoNegativa { get; set; }
        public string? CedulaTestigoNegativa { get; set; }

        // E — Revocatoria
        public string? CedulaRevocatoria { get; set; }
        public string? MotivoRevocatoria { get; set; }

        // E — Revocatoria (campos mapeados a plantilla)
        public string? NombrePacienteRevocatoria { get; set; }
        public string? CedulaPacienteRevocatoria { get; set; }
        public string? NombreProfesionalRevocatoria { get; set; }
        public string? RepresentanteRevocatoria { get; set; }
        public string? CedulaRepresentanteRevocatoria { get; set; }
        public string? ParentescoRevocatoria { get; set; }
    }
}
