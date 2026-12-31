xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                trigger [|OnAfterGetRecord|]() // Cognitive Complexity: 14 (threshold >=15)
                var
                    i: Integer;
                begin
                    if true then                    // +1 (nesting = 0)
                        if true then                // +2 (nesting = 1)
                            if true then            // +3 (nesting = 2)
                                if true then        // +4 (nesting = 3)
                                    i += 1;
                    while true do                   // +1 (nesting = 0)
                        if true then                // +2 (nesting = 1)
                            i += 1;
                    repeat                          // +1 (nesting = 0)
                        i += 1;
                    until true;
                    if true then                    // +0 Guard Clause
                        MyElement.FieldError(MyElement."No.");
                end;
            }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
    }
}
