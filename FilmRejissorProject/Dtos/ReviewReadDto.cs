namespace FilmRejissorProject.Dtos
{
    public class ReviewReadDto
    {
        public int Id { get; set; }
        public string ReviewerName { get; set; }
        public string Comment { get; set; }
        public int Rating { get; set; }
        public int FilmId { get; set; }
    }
}
