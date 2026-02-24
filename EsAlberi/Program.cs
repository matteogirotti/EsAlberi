namespace EsAlberi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Node<string> root = new Node<string>("Root");
            Node<string> A = new Node<string>("A");
            Node<string> B = new Node<string>("B");
            Node<string> C = new Node<string>("C");

            root.AddChild(A);
            root.AddChild(B);
            A.AddChild(C);

            root.StampaLivelli();
            Console.WriteLine(" ");
            root.StampaAlbero();
        }
    }
}
