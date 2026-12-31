table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; Blocked; Boolean) { }
    }

    procedure MyProcedure(SkipCheck: Boolean): Boolean
    var
        IsHandled: Boolean;
    begin
#if not CLEAN25
        if not [|ishandled|] then
            exit(not [|skipcheck|]);
#endif
        exit(not [|blocked|]);
    end;
}
