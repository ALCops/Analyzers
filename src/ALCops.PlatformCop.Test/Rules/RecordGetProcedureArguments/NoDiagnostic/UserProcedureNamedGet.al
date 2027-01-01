codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    begin
        [|Get('A', 'B', 'C')|];
    end;

    procedure Get(First: Text; Second: Text; Third: Text)
    begin
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Object Type"; Option) { OptionMembers = Table,Report; }
        field(2; "Object ID"; Integer) { }
    }

    keys
    {
        key(PK; "Object Type", "Object ID") { }
    }

    procedure MyProcedure()
    begin
        [|Rec.Get('A', 'B', 'C')|];
        [|Get('A', 'B', 'C')|];
    end;

    procedure Get(First: Text; Second: Text; Third: Text)
    begin
    end;
}
