namespace FilmRejissorProject.Dtos
{
    public class FilmCreateDto
    {
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string Genre { get; set; }
        public int DirectorId { get; set; }
    }
}
