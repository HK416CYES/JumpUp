-- Compatibility entry point for earlier Lua scripts.
-- Namespace aliases are now centralized and no longer expose the obsolete ABMgr.
require 'bootstrap.Namespaces'
Json = require 'JsonUtility'
return { Json = Json, ResourceService = ResourceService, GameBridge = GameBridge }
