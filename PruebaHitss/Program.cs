using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Linq;
using System.Threading;

class Program
{
    // Tiempo de espera general entre acciones 
    const int TIEMPO_ESPERA_MS = 1500;

    static void Main(string[] args)
    {
        // Configuración del navegador Chrome
        ChromeOptions opcionesNavegador = new ChromeOptions();
        opcionesNavegador.AddArgument("--start-maximized");
        opcionesNavegador.AddExcludedArgument("enable-logging"); 

        // Iniciamos el navegador y ejecutamos los pasos
        using (IWebDriver navegador = new ChromeDriver(opcionesNavegador))
        {
            AbrirMercadoLibre(navegador);          
            SeleccionarMexico(navegador);          
            BuscarProducto(navegador, "playstation 5"); 
            AplicarFiltroNuevo(navegador);        
            AplicarFiltroLocal(navegador);         
            OrdenarPorMayorPrecio(navegador);     
            ImprimirProductos(navegador, 5);      
        }
    }

    // Abrir la página de MercadoLibre
    static void AbrirMercadoLibre(IWebDriver navegador)
    {
        navegador.Navigate().GoToUrl("https://www.mercadolibre.com");
        Console.WriteLine("Abriendo MercadoLibre...");
        Thread.Sleep(TIEMPO_ESPERA_MS); 
    }

    // Seleccionar México como país si no está seleccionado
    static void SeleccionarMexico(IWebDriver navegador)
    {
        try
        {
            IWebElement opcionMexico = navegador.FindElement(By.XPath("//a[contains(text(),'México')]"));
            opcionMexico.Click();
            Console.WriteLine("Seleccionando país: México");
            Thread.Sleep(TIEMPO_ESPERA_MS); 
        }
        catch
        {
            Console.WriteLine("No encontré la opción de México, probablemente ya estás en la versión MX.");
        }
    }

    // Buscar un producto en la barra de búsqueda
    static void BuscarProducto(IWebDriver navegador, string terminoBusqueda)
    {
        IWebElement cajaBusqueda = navegador.FindElement(By.Name("as_word"));
        cajaBusqueda.SendKeys(terminoBusqueda); 
        cajaBusqueda.Submit();                   
        Console.WriteLine($"Buscando '{terminoBusqueda}'...");
        Thread.Sleep(TIEMPO_ESPERA_MS);
    }

    // Aplicar filtro "Nuevo" en los resultados
    static void AplicarFiltroNuevo(IWebDriver navegador)
    {
        try
        {
            IWebElement filtroNuevo = navegador.FindElement(By.XPath("//span[text()='Nuevo']"));
            filtroNuevo.Click();
            Console.WriteLine("Filtro aplicado: Nuevo");
            Thread.Sleep(TIEMPO_ESPERA_MS); 
        }
        catch
        {
            Console.WriteLine("No encontré el filtro 'Nuevo'.");
        }
    }

    // Aplicar filtro "Local" en los resultados
    static void AplicarFiltroLocal(IWebDriver navegador)
    {
        try
        {
            IWebElement filtroLocal = navegador.FindElement(By.XPath("//a[.//span[text()='Local']]"));
            ((IJavaScriptExecutor)navegador).ExecuteScript("arguments[0].scrollIntoView(true);", filtroLocal);
            filtroLocal.Click();
            Console.WriteLine("Filtro aplicado: Local");
            Thread.Sleep(TIEMPO_ESPERA_MS); 
        }
        catch
        {
            Console.WriteLine("No encontré el filtro 'Local'.");
        }
    }

    // Ordenar resultados por mayor precio
    static void OrdenarPorMayorPrecio(IWebDriver navegador)
    {
        try
        {
            IWebElement botonOrdenar = navegador.FindElement(By.CssSelector("div.ui-search-sort-filter button"));
            botonOrdenar.Click();
            Thread.Sleep(TIEMPO_ESPERA_MS);

            IWebElement opcionMayorPrecio = navegador.FindElement(By.XPath("//span[text()='Mayor precio']"));
            opcionMayorPrecio.Click();
            Console.WriteLine("Ordenado por mayor precio.");
            Thread.Sleep(TIEMPO_ESPERA_MS); 
        }
        catch
        {
            Console.WriteLine("No se pudo ordenar por mayor precio.");
        }
    }

    // Imprimir los primeros productos encontrados
    static void ImprimirProductos(IWebDriver navegador, int cantidad)
    {

        var listaProductos = navegador.FindElements(By.CssSelector("a.poly-component__title"));
        var listaPrecios = navegador.FindElements(By.CssSelector("span.andes-money-amount"))
                                    .Where(p => !p.GetAttribute("class").Contains("poly-phrase-price"))
                                    .ToList();

        Console.WriteLine($"\nPrimeros {cantidad} productos:");
        for (int i = 0; i < Math.Min(cantidad, listaProductos.Count); i++)
        {
            string nombre = listaProductos[i].Text;
            string precio = (i < listaPrecios.Count) ? listaPrecios[i].Text : "No disponible";
            Console.WriteLine($"{i + 1}. {nombre} - {precio}");
        }

        Console.WriteLine("\nFin de la extracción de productos.");
    }
}
