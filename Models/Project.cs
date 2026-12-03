namespace Portfolio.Models;

public class Project
{
    public string Slug { get; set; } = "";
    public string Title { get; set; } = "";
    public string Summary { get; set; } = "";
    public string? ImageUrl { get; set; }
    public string? RepoUrl { get; set; }

    /// <summary>Enlace externo opcional (noticia, publicación...) que se muestra en la tarjeta.</summary>
    public string? LinkUrl { get; set; }
    public string? LinkLabel { get; set; }
    public string? LogoUrl { get; set; }

    /// <summary>Icono de Material Symbols para la tarjeta cuando no hay imagen.</summary>
    public string? Icon { get; set; }
    public string? Badge { get; set; }
    public bool Featured { get; set; }

    /// <summary>Valores de filtro: power-platform, web, desktop, other.</summary>
    public List<string> Categories { get; set; } = [];
    public List<string> Technologies { get; set; } = [];

    /// <summary>Si existe, el proyecto tiene página de caso de estudio (/projects/{slug}).</summary>
    public CaseStudy? Case { get; set; }
}

public class CaseStudy
{
    public string Category { get; set; } = "";
    public string Role { get; set; } = "";
    public string Duration { get; set; } = "";
    public string Result { get; set; } = "";
    public string MainStack { get; set; } = "";
    public string Intro { get; set; } = "";
    public string ChallengeTitle { get; set; } = "";
    public List<string> ChallengeParagraphs { get; set; } = [];
    public string? CodeFile { get; set; }
    public string? CodeLang { get; set; }
    public string? Code { get; set; }
    public string? ImpactTitle { get; set; }
    public string? ImpactText { get; set; }
    public string? DemoUrl { get; set; }
    public string? DemoLabel { get; set; }
    public string? PressUrl { get; set; }
    public string? PressLabel { get; set; }
    public string? PhotoUrl { get; set; }
    public string? PhotoCaption { get; set; }
    public string? PrototypeUrl { get; set; }
    public string? PrototypeAlt { get; set; }
    public List<GalleryImage> Gallery { get; set; } = [];
}

public class GalleryImage
{
    public string Url { get; set; } = "";
    public string Alt { get; set; } = "";
}

public record HomeViewModel(IReadOnlyList<Project> Projects, Project? Featured);
