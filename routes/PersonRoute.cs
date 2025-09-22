namespace CRUD.routes;

public static class PersonRoute
{
    public static void PersonRoutes(this WebApplication app)
    {
        app.MapGet(pattern: "person", () => "Olá ");

    }
}