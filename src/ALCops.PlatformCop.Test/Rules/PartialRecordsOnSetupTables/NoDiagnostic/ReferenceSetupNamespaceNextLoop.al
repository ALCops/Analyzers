namespace MyPublisher.MyExtension.Setup;

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyPostingSetup: Record MyPublisher.MyExtension.Setup.MyPostingSetup;
    begin
        [|MyPostingSetup.SetLoadFields(Description)|];
        if MyPostingSetup.FindSet() then
            repeat
                Message(MyPostingSetup.Description);
            until MyPostingSetup.Next() = 0;
    end;
}

table 50100 MyPostingSetup
{
    fields
    {
        field(1; "Gen. Bus. Posting Group"; Code[20]) { }
        field(2; "Gen. Prod. Posting Group"; Code[20]) { }
        field(3; Description; Text[100]) { }
        field(4; Amount; Decimal) { }
    }

    keys
    {
        key(PK; "Gen. Bus. Posting Group", "Gen. Prod. Posting Group") { }
    }
}