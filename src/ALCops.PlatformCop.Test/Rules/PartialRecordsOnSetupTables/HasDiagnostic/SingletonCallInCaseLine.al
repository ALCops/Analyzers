codeunit 50100 MyCodeunit
{
    procedure MyProcedure(Choice: Integer)
    var
        MySetup: Record MySetup;
    begin
        case Choice of
            1:
                begin
                    [|MySetup.SetLoadFields(Description)|];
                    MySetup.Get();
                    Message(MySetup.Description);
                end;
            else
                MySetup.Reset();
        end;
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