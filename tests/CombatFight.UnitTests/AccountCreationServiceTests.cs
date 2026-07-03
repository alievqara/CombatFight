using CombatFight.Application.Features.Players;
using CombatFight.Domain.Enums;
using CombatFight.Persistence.Repositories;

namespace CombatFight.UnitTests;

public sealed class AccountCreationServiceTests
{
    [Fact]
    public async Task Registration_creates_complete_starter_account()
    {
        var players = new PlayerService(new PlayerRepository());
        var accounts = new AccountCreationService(players);

        var started = await accounts.BeginAsync(101);
        var nickname = await accounts.SubmitNicknameAsync(101, "QaraWolf");
        var completed = await accounts.ChooseAvatarAsync(101, CharacterType.Wolf);

        Assert.Equal(RegistrationStep.AwaitingNickname, started.Step);
        Assert.Equal(RegistrationStep.AwaitingAvatar, nickname.Step);
        Assert.True(completed.Success);
        Assert.NotNull(completed.Player);
        Assert.Equal("QaraWolf", completed.Player.Username);
        Assert.Equal(CharacterType.Wolf, completed.Player.CurrentCharacter!.Type);
        Assert.Equal(3, completed.Player.InventoryItems.Count);
        Assert.Equal(2, completed.Player.InventoryItems.Count(x => x.IsEquipped));
        Assert.True(completed.Player.Power > 0);
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("nickname with spaces")]
    [InlineData("nickname!")]
    public async Task Registration_rejects_invalid_nickname(string nickname)
    {
        var accounts = new AccountCreationService(new PlayerService(new PlayerRepository()));
        await accounts.BeginAsync(202);

        var result = await accounts.SubmitNicknameAsync(202, nickname);

        Assert.False(result.Success);
        Assert.Equal(RegistrationStep.AwaitingNickname, result.Step);
    }

    [Fact]
    public async Task Registration_rejects_duplicate_nickname_case_insensitively()
    {
        var players = new PlayerService(new PlayerRepository());
        var accounts = new AccountCreationService(players);
        await accounts.BeginAsync(1);
        await accounts.SubmitNicknameAsync(1, "QaraWolf");
        await accounts.ChooseAvatarAsync(1, CharacterType.Wolf);
        await accounts.BeginAsync(2);

        var duplicate = await accounts.SubmitNicknameAsync(2, "qarawolf");

        Assert.False(duplicate.Success);
        Assert.Equal(RegistrationStep.AwaitingNickname, duplicate.Step);
    }
}
