using Hangfire;
using Microsoft.AspNetCore.Mvc;

namespace ProjectHangFire.Controllers
{
    public class ProdutosController : ControllerBase
    {
        [HttpGet]
        [Route("login")]
        public string Login()
        {
            //Fire-andForget - Job é executado somente uma vez
            var jobId = BackgroundJob.Enqueue(() => Console.WriteLine("Bem vindo a loja virtual!"));
            return $"Job ID: {jobId}. Email de boas vindas enviado ao cliente!";
        }

        [HttpGet]
        [Route("produtoCheckout")]
        public string CheckoutProduto()
        {
            //Delayed - Job também executado somente um vez, mas NÂO imediatament após algum tempo
            var jobId = BackgroundJob.Schedule(() => Console.WriteLine("Seu produto foi incluido no checkout!"),
                TimeSpan.FromSeconds(20));
            return $"Jod ID: {jobId}. Produto add ao seu checkout com sucesso!";
        }

        [HttpGet]
        [Route("produtoPagamento")]
        public string ProdutoPagamento()
        {
            //Fire-and-Forget - Job é executado somente uma vez
            var parentJobId = BackgroundJob.Enqueue(() => Console.WriteLine("Seu pgto foi realizado com sucesso!"));

            //Continuations - Job é executado quando o job pai é executado
            BackgroundJob.ContinueJobWith(parentJobId, () => Console.WriteLine("Pgto do produto enviado!"));

            return "Você concluio seu pagamento e seu recibo foi enviado via e-mail!";
        }

        [HttpGet]
        [Route("ofertasDia")]
        public string OfertasDias()
        {
            //Recurring Job - este job é executado muitas vezes em um cronograma especifico.
            RecurringJob.AddOrUpdate(() => Console.WriteLine("Envio de produtos similares e sugestões de compra"), Cron.Daily);

            return "## Oferta enviada!##";
        }
    }
}
