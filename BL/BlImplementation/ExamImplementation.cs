namespace BlImplementation
{
    internal class ExamImplementation : BlApi.IExam
    {
        private DalApi.IDal _dal = DalApi.Factory.Get;

        public int Create(BO.Exam exam)
        {
            int id = _dal.Exam.Create(BO.Tools.ToDO(exam));

            return id;
        }

        public BO.Exam? Read(int id)
        {
            DO.Exam? exam = _dal.Exam.Read(id);

            if (exam == null)
                return null;

            return BO.Tools.ToBO(exam);
        }

        public BO.Exam? Read(Func<BO.Exam, bool> filter)
        {
            var exams = _dal.Exam.ReadAll();

            var exam = exams
                .Select(e => BO.Tools.ToBO(e))
                .FirstOrDefault(filter);

            return exam;
        }

        public List<BO.Exam> ReadAll(Func<BO.Exam, bool>? filter = null)
        {
            var exams = _dal.Exam.ReadAll()
                .Select(e => BO.Tools.ToBO(e))
                .ToList();

            var result = exams
                .Where(filter == null ? e => true : filter)
                .ToList();

            if (result.Count == 0)
                return exams;

            return result;
        }

        public void Update(BO.Exam exam)
        {
            _dal.Exam.Update(BO.Tools.ToDO(exam));
        }

        public void Delete(int id)
        {
            _dal.Exam.Delete(id);
        }
    }
}