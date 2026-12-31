codeunit 50100 MyCodeunit
{
    procedure [|Refresh|]() // Cognitive Complexity: 14 (threshold >=15)
    var
        Helper: Codeunit Helper;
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
        Helper.Relay();                 // +0 no recursion
    end;
}

codeunit 50101 Helper
{
    procedure Relay()
    var
        Other: Codeunit Other;
    begin
        Other.Refresh();
    end;
}

codeunit 50102 Other
{
    procedure Refresh()
    begin
    end;
}
