codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MySetup: Record MySetup;
    begin
        // The next statement only needs one field
        #pragma warning disable AA0001
        [|MySetup.SetLoadFields(Description)|];
        #pragma warning restore AA0001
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