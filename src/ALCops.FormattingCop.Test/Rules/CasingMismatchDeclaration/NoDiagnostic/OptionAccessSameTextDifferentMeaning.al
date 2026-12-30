enum 50100 FirstStatus
{
    value(0; Open) { }
}

enum 50101 SecondStatus
{
    value(0; open) { }
}

table 50100 First
{
    fields
    {
        field(1; Status; Enum FirstStatus) { }
        field(2; MyRelation; Integer)
        {
            // Every name is resolved on its own in a filter.
            TableRelation = if (Status = const(FirstStatus::[|Open|])) Second.MyField else Second.MyField where(Status = const(SecondStatus::[|open|]));
        }
        field(3; Kind; Enum FirstStatus) { }
        field(4; database; Integer) { }
    }
}

table 50101 Second
{
    fields
    {
        field(1; Status; Enum SecondStatus) { }
        field(2; MyField; Integer) { }
        field(3; kind; Enum SecondStatus) { }
    }
}

codeunit 50100 Shared
{
    procedure MyProcedure(var FirstRecord: Record First; var SecondRecord: Record Second)
    var
        // Equal text on the right of `::` in one method: a value of two enums, the codeunit, the page and a variable.
        SHARED: Integer;
    begin
        FirstRecord.Status := FirstRecord.Status::[|Open|];
        SecondRecord.Status := SecondRecord.Status::[|open|];
        FirstRecord.Status := FirstRecord.Status::[|Open|];
        SecondRecord.Status := SecondRecord.Status::[|open|];
        SHARED := Codeunit::[|Shared|];
        SHARED := Page::[|shared|];
        // The keyword before `::` can have the same text as a reference to a field.
        SHARED := [|Database|]::First;
        SHARED := FirstRecord.[|database|];
    end;
}

page 50100 shared { }

report 50100 MyReport
{
    dataset
    {
        // Outside a method the left side has the same text in both data items.
        dataitem(FirstItem; First)
        {
            column(FirstColumn; Format([|Kind|]::[|Open|])) { }
        }
        dataitem(SecondItem; Second)
        {
            column(SecondColumn; Format([|kind|]::[|open|])) { }
        }
    }
}