codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        [|SetLoadFields(Description)|];
        #if not CLEAN25
        FindFirst();
        #endif
        #if CLEAN25
        Reset();
        #endif
        #pragma warning disable AA0001
        Delete();
        #pragma warning restore AA0001
        #region Last
        Message('');
        #endregion
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Description; Text[100]) { }
    }

    keys
    {
        key(PK; "No.") { Clustered = true; }
    }
}
