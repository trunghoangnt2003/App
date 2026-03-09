using ContactsApp.Models;

namespace ContactsApp.Repositories;

public interface IFlashCardRepository
{
    List<FlashCardDto> GetAll();
    FlashCardDto? GetById(string id);
    FlashCardDto? GetRandom();
    List<FlashCardDto> GetByCategory(string category);
    FlashCardDto Create(FlashCardDto card);
    FlashCardDto Update(string id, FlashCardDto card);
    void UpdateReviewStats(string id, bool correct);
    bool Delete(string id);
    int Count();
    void SeedDefaultCards();
}
