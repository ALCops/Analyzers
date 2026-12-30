codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MySetup: Record MySetup;
    begin
        [|MySetup.SetLoadFields(Description)|];
        #if not CLEAN25
        MySetup.Get();
        #endif
        #if CLEAN25
        MySetup.FindFirst();
        #endif
        #pragma warning disable AA0001
        Message(MySetup.Description);
        #pragma warning restore AA0001
        #region Second
        MySetup.Reset();
        #endregion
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