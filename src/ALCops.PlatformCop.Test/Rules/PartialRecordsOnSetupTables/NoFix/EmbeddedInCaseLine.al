codeunit 50100 MyCodeunit
{
    procedure MyProcedure(Partial: Boolean)
    var
        MySetup: Record MySetup;
    begin
        case Partial of
            true:
                [|MySetup.SetLoadFields(Description)|];
        end;
        MySetup.Get();
        Message(MySetup.Description);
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