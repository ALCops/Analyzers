table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; Blocked; Boolean) { }
    }

    procedure IsValid(): Boolean
    begin
    end;

    procedure MyProcedure(SkipCheck: Boolean): Boolean
    var
        IsHandled: Boolean;
    begin
#if not CLEAN25
        if not [|IsHandled|] then
            exit(not [|SkipCheck|]);
#endif
        if not [|IsValid|] then
            exit(false);
        exit(not [|Blocked|]);
    end;
}
