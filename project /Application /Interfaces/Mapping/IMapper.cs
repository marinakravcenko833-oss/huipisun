namespace project.Application.Interfaces.Mapping;

public interface IMapper<in TIn, out TOut>
{
    TOut Map(TIn input);
}