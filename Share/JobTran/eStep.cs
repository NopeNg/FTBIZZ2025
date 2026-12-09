namespace Share.JobTran
{
    public class eStep
    {
        public eStep(string id, string name, string mail)
        {
            this.Id = id;
            this.Name = name;
            this.Mail = mail;
        }
        public string Id { get; set; }
        public string Name { get; set; }
        public string Mail { get; set; }
    }
}
