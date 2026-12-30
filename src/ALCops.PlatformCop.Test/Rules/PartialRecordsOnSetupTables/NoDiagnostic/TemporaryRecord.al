codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        TempMySetup: Record MySetup temporary;
    begin
        [|TempMySetup.SetLoadFields(Description)|];
        if TempMySetup.Get() then
            Message(TempMySetup.Description);
    end;
}

table 50100 MySetup
{
    fields
    {
        field(1; "Primary Key"; Code[10]) { }
        field(2; Description; Text[100]) { }
        field(3; Amount; Decimal) { }
    }

    keys
    {
        key(PK; "Primary Key") { }
    }
}