var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () =>
{
    var slotName = Environment.GetEnvironmentVariable("WEBSITE_SLOT_NAME") ?? "Production";
    var version = Environment.GetEnvironmentVariable("APP_VERSION") ?? "1.0.0";
    var featureFlag = builder.Configuration.GetValue<string>("FeatureFlags:EnableNewFeature") ?? "false";
    var connectionString = builder.Configuration.GetConnectionString("DemoDb") ?? "Não configurado";
    var stickyId = Environment.GetEnvironmentVariable("SLOT_STICKY_ID") ?? "Não configurado";

    return Results.Content($$"""

                                 <!DOCTYPE html>
                                 <html>
                                 <head><meta charset='utf-8'><title>Slot Demo</title>
                                 <style>body{font-family:system-ui;padding:2rem;background:#f5f5f5}.card{background:#fff;padding:1.5rem;border-radius:8px;box-shadow:0 2px 8px rgba(0,0,0,.1);max-width:500px}
                                 li{margin:.5rem 0}.swapped{color:#107c10}.sticky{color:#d13438}.note{font-size:.85rem;color:#666;margin-top:1rem}
                                 </style></head>
                                 <body>
                                     <div class='card'>
                                         <h2>Azure Deployment Slots</h2>
                                         <ul>
                                             <li><strong>Slot Ativo:</strong> {{slotName}}</li>
                                             <li><strong>Versão do App:</strong> {{version}}</li>
                                             <li class='swapped'>Feature Flag (Swappable): {{featureFlag}}</li>
                                             <li class='sticky'>Connection String (Sticky): {{connectionString}}</li>
                                             <li class='sticky'> Slot ID (Sticky): {{stickyId}}</li>
                                         </ul>
                                         <p class='note'><strong>Sticky:</strong> Permanece no slot após o swap.<br><strong>Swappable:</strong> Troca junto com o código.</p>
                                     </div>
                                 </body>
                                 </html>
                             """, "text/html");
});

app.MapGet("/api/info", () => new
{
    Slot = Environment.GetEnvironmentVariable("WEBSITE_SLOT_NAME") ?? "Production",
    Version = Environment.GetEnvironmentVariable("APP_VERSION") ?? "1.0.0",
    FeatureFlag = builder.Configuration.GetValue<string>("FeatureFlags:EnableNewFeature") ?? "false",
    ConnectionString = builder.Configuration.GetConnectionString("DemoDb"),
    StickyId = Environment.GetEnvironmentVariable("SLOT_STICKY_ID")
});

await app.RunAsync();