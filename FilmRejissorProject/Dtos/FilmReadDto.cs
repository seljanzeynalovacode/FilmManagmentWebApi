namespace FilmRejissorProject.Dtos
{
    public class FilmReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string Genre { get; set; }
        public int DirectorId { get; set; }
        public string DirectorName { get; internal set; }
        public string DirectorSurname { get; internal set; }
    }
}
